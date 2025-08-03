using AutoMapper;
using Maad.EndPoints.Web.StartupExtentions;
using Maad.Infra.Tools.Caching.Microsoft;
using Maad.Utilities.Configurations;
using Maad.Utilities.Services.Chaching;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Caching.Distributed;
using Microsoft.Extensions.Caching.StackExchangeRedis;
using Sahmie.Endpoint.EndPoints.GrpcService.Maper;
using Sahmie.Endpoint.EndPoints.GrpcService.Protos;
using Sahmie.Endpoint.EndPoints.GrpcService.Services;
using Sahmie.Infra.Sql.Command.Common;
using Sahmie.Infra.Sql.Query.Common;
using Sahmie.Shared.GrpcConfig.Authentication;
using Serilog;
using Serilog.Sinks.Elasticsearch;
using SingelWindow.CompletionInfo.GrpcClientService.protos.CompletionInfoUmrah;
using SingelWindow.ExternalApiGrpcClientService.ExternalApi.BankMellat.Interface;
using SingelWindow.ExternalApiGrpcClientService.ExternalApi.BankMellat.Repository;
using SingelWindow.ExternalApiGrpcClientService.ExternalApi.Interface;
using SingelWindow.ExternalApiGrpcClientService.ExternalApi.RegisterOmreh.Interface;
using SingelWindow.ExternalApiGrpcClientService.ExternalApi.RegisterOmreh.Repository;
using SingelWindow.ExternalApiGrpcClientService.ExternalApi.Repository;
using SingelWindow.GrpcService.protos.ExternalApi;
using SingleWindow.CompletionInfo.GrpcClientService.umrah.Interface;
using SingleWindow.CompletionInfo.GrpcClientService.umrah.Repositry;
using SingleWindow.ExternalApiGrpcClientService.ExternalApi.BankMelli.Interface;
using SingleWindow.ExternalApiGrpcClientService.ExternalApi.BankMelli.Repository;
using System.Security.Claims;

namespace Sahmie.Endpoint.EndPoints.GrpcService
{
    public class Startup
    {
        public Startup(IConfiguration configuration)
        {
            Configuration = configuration;
        }

        public IConfiguration Configuration { get; }

        private void ConfigureLogging()
        {
            var elasticUserName = Configuration["ElasticLogConfiguration:username"];
            var elasticPassword = Configuration["ElasticLogConfiguration:password"];

            var NumberReplicas = int.Parse(Configuration["ElasticLogConfiguration:NumberOfReplicas"]);
            var NumberShards = int.Parse(Configuration["ElasticLogConfiguration:NumberOfShards"]);
            var IndexFormat = Configuration["ElasticLogConfiguration:IndexFormat"];
            Log.Logger = new LoggerConfiguration()
                .Enrich.FromLogContext()
                .Enrich.WithEnvironmentName()
                .Enrich.WithProcessName()
                .Enrich.WithMemoryUsage()
                .Enrich.WithClientIp()
                .ReadFrom.Configuration(Configuration)
                .WriteTo.Console()
                .WriteTo.Debug()
                .WriteTo.Elasticsearch(new ElasticsearchSinkOptions(new Uri(Configuration["ElasticLogConfiguration:Uri"]))
                {
                    AutoRegisterTemplate = true,
                    AutoRegisterTemplateVersion = AutoRegisterTemplateVersion.ESv7,
                    IndexFormat = $"{IndexFormat}-{{0:yyyy-MM}}",
                    OverwriteTemplate = true,
                    DetectElasticsearchVersion = true,
                    NumberOfReplicas = NumberReplicas,
                    NumberOfShards = NumberShards,
                    ModifyConnectionSettings = x => x.BasicAuthentication(elasticUserName, elasticPassword),
                    FailureCallback = (logEvent, exception) => Console.WriteLine($"Unable to submit event: {logEvent.MessageTemplate}, Exception: {exception.Message}")
                })
                .CreateLogger();
        }

        public void ConfigureServices(IServiceCollection services)
        {
            ConfigureLogging();

            Log.Logger.Information("Sahmie Grpc started...");

            services.AddMaadApiServices(Configuration)
              .AddSerilog();
            ThreadPool.SetMinThreads(1000, 1000);

            services.AddHttpContextAccessor();

            services.AddDistributedMemoryCache();
            services.AddMemoryCache();
            services.AddSession(options =>
            {
                // Set a short timeout for easy testing.
                options.IdleTimeout = TimeSpan.FromSeconds(10);
                options.Cookie.HttpOnly = true;
                // Make the session cookie essential
                options.Cookie.IsEssential = true;
            });

            services.AddMvc();

            #region DbContext
            services.AddDbContext<SahmieCommandDbContext>(c =>
                c.UseSqlServer(Configuration.GetConnectionString("SahmieCommandCnn")));
            services.AddDbContext<SahmieQueryDbContext>(c =>
                c.UseSqlServer(Configuration.GetConnectionString("SahmieQueryCnn")));
            #endregion

            #region GRPC Config

            services.AddWindowsService();
            services.AddTransient<ApiKeyInterceptor>();
            services.AddTransient<AuthInterceptor>();

            services.Configure<GrpcApiKeySettings>(Configuration.GetSection("GrpcSettings:ApiKeySettings"));
            services.Configure<GrpcSettings>(Configuration.GetSection("GrpcSettings"));

            services.AddScoped<sahmieUmrahServices>();
            services.AddGrpc(options =>
            {
                options.EnableDetailedErrors = true;
                options.Interceptors.Add<ApiKeyInterceptor>();
            });


            services.AddScoped<IDispatchMelliRepositry, DispatchMelliRepositry>();
            services.AddScoped<IBankingserviserOmereMellatRepository, BankingserviserOmereMellatRepository>();
            services.AddScoped<IServiceExternalRepository, ServiceExternalRepository>();
            services.AddScoped<IRegisterOmrehRepository, RegisterOmrehRepository>();
            services.AddGrpcClient<ExternalApiProtoService.ExternalApiProtoServiceClient>
                (options =>
                {
                    options.Address = new Uri(Configuration["GrpcSettings:ExternalApiUrl"]);
                }).AddInterceptor(provider => provider.GetRequiredService<AuthInterceptor>());

            services.AddScoped<IUmrahCompletionInfoRepository, UmrahCompletionInfoRepository>();

            services.AddGrpcClient<CompletioninfProtoService.CompletioninfProtoServiceClient>
                (options =>
                {
                    options.Address = new Uri(Configuration["GrpcSettings:CompletionInfoUrl"]);
                }).AddInterceptor(provider => provider.GetRequiredService<AuthInterceptor>());

            //services.AddScoped<IRegisterOmrehRepository, RegisterOmrehRepository>();
            //services.AddScoped<ISahmiehOmrehRepository, SahmiehOmrehRepository>();
            //services.AddScoped<IDispatchMelliRepositry, DispatchMelliRepositry>();





            //services.AddScoped<IBasicInfoRepository, BasicInfoRepository>();
            //services.AddGrpcClient<BasiceInfoProtoService.BasiceInfoProtoServiceClient>
            //(options =>
            //{
            //    options.Address = new Uri(Configuration["GrpcSettings:BasicInfoUrl"]);
            //}).AddInterceptor(provider => provider.GetRequiredService<AuthInterceptor>());

            #endregion GRPC Config

            services.AddAutoMapper(typeof(SahmieUmrahGrpcMapConfig));
            var mapperConfig = new MapperConfiguration(mc =>
            {
                mc.AddProfile(new SahmieUmrahGrpcMapConfig());
            });

            IMapper mapper = mapperConfig.CreateMapper();
            services.AddSingleton(mapper);
            mapperConfig.AssertConfigurationIsValid();

            #region REDIS CONFIG

            var redisCacheOptions = Configuration.GetSection("RedisCacheOptions");
            if (bool.Parse(redisCacheOptions.GetSection("Enabled").Value))
            {
                services.AddStackExchangeRedisCache(options =>
                {
                    options.Configuration = redisCacheOptions.GetSection("ConnectionString").Value;
                }).AddSingleton<IDistributedCache, RedisCache>()
                  .AddSingleton<ICacheAdapter, DistributedCacheAdapter>();
            }

            //var redisConnectionString = redisCacheOptions.GetSection("ConnectionString").Value;
            //services.AddSingleton<IConnectionMultiplexer>(ConnectionMultiplexer.Connect(redisConnectionString));
            //services.AddSingleton<RedisRepository<CachDataCoplitioninfo>>(sp =>
            //{
            //    var multiplexer = sp.GetRequiredService<IConnectionMultiplexer>();
            //    var distributedCache = sp.GetRequiredService<IDistributedCache>();
            //    return new RedisRepository<CachDataCoplitioninfo>(distributedCache, multiplexer);
            //});

            #endregion REDIS CONFIG

            #region CacheKeys

            //services.Configure<CacheKeys>(Configuration.GetSection("CacheKeys"));

            //services.AddSingleton<CacheKeys>();

            #endregion CacheKeys
        }

        public void Configure(IApplicationBuilder app, IWebHostEnvironment env, MaadConfigurationOptions maadConfigurations)
        {
            app.UseSerilogRequestLogging(options =>
            {
                options.EnrichDiagnosticContext = async (diagnosticContext, httpContext) =>
                {
                    diagnosticContext.Set("RequestHost", httpContext.Request.Host.Value);
                    diagnosticContext.Set("RequestScheme", httpContext.Request.Scheme);
                    diagnosticContext.Set("QueryString", httpContext.Request.QueryString);
                    diagnosticContext.Set("UserName", httpContext.User.Identity != null && httpContext.User.Identity.IsAuthenticated ? httpContext.User.Identity.Name : "unknown");
                    diagnosticContext.Set("UserID", httpContext.User.Identity != null && httpContext.User.Identity.IsAuthenticated ? httpContext.User.Claims.FirstOrDefault(x => x.Type == ClaimTypes.NameIdentifier).Value : "noid");
                };
                options.MessageTemplate = "{RequestMethod} {RequestBody}{RequestPath}{QueryString} responded {StatusCode} in {Elapsed:0.0000} ms";
            });

            app.UseMaadApiConfigure(maadConfigurations, env);

            app.UseEndpoints(endPoints =>
            {
                endPoints.MapGrpcService<sahmieUmrahServices>();
            });
        }
    }
}