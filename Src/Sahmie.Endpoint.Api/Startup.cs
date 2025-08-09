using AutoMapper;
using Maad.EndPoints.Web.StartupExtentions;
using Maad.Infra.Tools.Caching.Microsoft;
using Maad.Utilities.Configurations;
using Maad.Utilities.Services.Chaching;
using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Caching.Distributed;
using Microsoft.Extensions.Caching.StackExchangeRedis;
using Microsoft.OpenApi.Models;
using Sahmie.Core.RequestResponse.SahmiehCerts.Queries.SahmiehCerts.GetAllKarevanOmreh;
using Sahmie.Endpoint.Api.Attributes;
using Sahmie.Infra.Sql.Command.Common;
using Sahmie.Infra.Sql.Command.ParrotTranslatorinitializers;
using Sahmie.Infra.Sql.Query.Common;
using Sahmie.Infra.Sql.Query.Mapper;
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



//using SingelWindow.ExternalApiGrpcClientService.ExternalApi.BankMellat.Interface;
//using SingelWindow.ExternalApiGrpcClientService.ExternalApi.BankMellat.Repository;
//using SingleWindow.ExternalApiGrpcClientService.ExternalApi.BankMelli.Interface;
//using SingleWindow.ExternalApiGrpcClientService.ExternalApi.BankMelli.Repository;
using System.Security.Claims;


namespace Sahmie.Endpoint.Api;

public class Startup
{
    public IConfiguration Configuration { get; }

    #region Constructor
    public Startup(IConfiguration configuration)
    {
        Configuration = configuration;
    }
    #endregion

    #region ConfigureLogging
    private void ConfigureLogging()
    {
        var elasticUserName = Configuration["ElasticLogConfiguration:username"];
        var elasticPassword = Configuration["ElasticLogConfiguration:password"];

        var NumberReplicas = int.Parse(Configuration["ElasticLogConfiguration:NumberOfReplicas"]);
        var NumberShards = int.Parse(Configuration["ElasticLogConfiguration:NumberOfShards"]);
        var IndexFormat = Configuration["ElasticLogConfiguration:IndexFormat"];
        //Log.Logger = new LoggerConfiguration()
        //    .Enrich.FromLogContext()
        //    .Enrich.WithEnvironmentName()
        //    .Enrich.WithProcessName()
        //    .Enrich.WithMemoryUsage()
        //    .Enrich.WithClientIp()
        //    .ReadFrom.Configuration(Configuration)
        //    .WriteTo.Console()
        //    .WriteTo.Debug()
        //    .WriteTo.Elasticsearch(new ElasticsearchSinkOptions(new Uri(Configuration["ElasticLogConfiguration:Uri"]))
        //    {
        //        AutoRegisterTemplate = true,
        //        AutoRegisterTemplateVersion = AutoRegisterTemplateVersion.ESv7,
        //        IndexFormat = $"{IndexFormat}-{{0:yyyy-MM}}",
        //        OverwriteTemplate = true,
        //        DetectElasticsearchVersion = true,
        //        NumberOfReplicas = NumberReplicas,
        //        NumberOfShards = NumberShards,
        //        ModifyConnectionSettings = x => x.BasicAuthentication(elasticUserName, elasticPassword),
        //        FailureCallback = (logEvent, exception) => Console.WriteLine($"Unable to submit event: {logEvent.MessageTemplate}, Exception: {exception.Message}")
        //    })
        //    .CreateLogger();
    }
    #endregion

    #region ConfigureServices
    public void ConfigureServices(IServiceCollection services)
    {
        ConfigureLogging();
        services.AddSwaggerGen();

        Log.Logger.Information("Sahmie started...");

        services.AddMaadApiServices(Configuration).AddSerilog();
        ThreadPool.SetMinThreads(200, 200);

        //services.AddScoped<ControllersAndActionDetector, ControllersAndActionDetector>();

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

        //services.AddScoped<IDispatchMelliRepositry, DispatchMelliRepositry>();
        //services.AddScoped<IBankingserviserOmereMellatRepository, BankingserviserOmereMellatRepository>();

        services.AddMvc();

        #region ParrotTranslator
        var parrotTranslatorSection = Configuration.GetSection("MaadConfigurations:Translator:ParrotTranslator");
        ParrotTranslatorInitializer.Initialize(parrotTranslatorSection.GetValue<string>("ConnectionString"),
                                          parrotTranslatorSection.GetValue<string>("SchemaName"),
                                          parrotTranslatorSection.GetValue<string>("TableName"));
        #endregion

        #region DbContext
        services.AddDbContext<SahmieCommandDbContext>(c =>
            c.UseSqlServer(Configuration.GetConnectionString("SahmieCommandCnn")));
        services.AddDbContext<SahmieQueryDbContext>(c =>
            c.UseSqlServer(Configuration.GetConnectionString("SahmieQueryCnn"),
                   options => options.UseQuerySplittingBehavior(QuerySplittingBehavior.SplitQuery))
                .UseQueryTrackingBehavior(QueryTrackingBehavior.NoTracking)); 
        #endregion

        #region GRPC Config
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

        //services.AddWindowsService();
        services.AddTransient<ApiKeyInterceptor>();
        services.AddTransient<AuthInterceptor>();
        services.Configure<GrpcApiKeySettings>(Configuration.GetSection("GrpcSettings:ApiKeySettings"));
        services.Configure<GrpcSettings>(Configuration.GetSection("GrpcSettings"));

        #endregion

        #region CacheKeys

        //services.Configure<CacheKeys>(Configuration.GetSection("CacheKeys"));

        #endregion

        #region AutoMapper
        services.AddAutoMapper(typeof(SahmieOmrehApiMapQueryConfig));
        var mapperConfig = new MapperConfiguration(mc =>
        {
            mc.AddProfile(new SahmieOmrehApiMapQueryConfig());
        });
        IMapper mapper = mapperConfig.CreateMapper();
        services.AddSingleton(mapper);
        mapperConfig.AssertConfigurationIsValid();
        #endregion

        #region RedisCache
        var redisCacheOptions = Configuration.GetSection("RedisCacheOptions");
        if (bool.Parse(redisCacheOptions.GetSection("Enabled").Value))
        {
            services.AddStackExchangeRedisCache(options =>
            {
                options.Configuration = redisCacheOptions.GetSection("ConnectionString").Value;
            }).AddSingleton<IDistributedCache, RedisCache>()
              .AddSingleton<ICacheAdapter, DistributedCacheAdapter>();
        }
        #endregion

        #region AddSwaggerGen
        services.AddSwaggerGen(cfg =>
        {
            cfg.AddSecurityDefinition("Authorization", new OpenApiSecurityScheme()
            {
                Type = SecuritySchemeType.ApiKey,
                In = ParameterLocation.Header,
                Name = "Authorization",
                Description = "You can get Authorization Token from '/api/Account/token'.",
            });

            cfg.OperationFilter<AuthorizationHeaderTokenOperationFilter>();
        });
        services.AddAuthentication(options =>
        {
            options.DefaultAuthenticateScheme = JwtBearerDefaults.AuthenticationScheme;
            options.DefaultChallengeScheme = JwtBearerDefaults.AuthenticationScheme;
            options.DefaultForbidScheme = "forbidScheme";
            options.AddScheme<AuthSchemeHandle>("forbidScheme", "Handle Forbidden");
        });
        #endregion
    }
    #endregion

    #region Configure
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
                diagnosticContext.Set("UserID", httpContext.User.Identity != null && httpContext.User.Identity.IsAuthenticated ? httpContext.User.Claims.FirstOrDefault(x => x.Type == "sub").Value : "noid");
            };
            options.MessageTemplate = "{RequestMethod} {RequestBody}{RequestPath}{QueryString} responded {StatusCode} in {Elapsed:0.0000} ms";
        });

        app.UseMaadApiConfigure(maadConfigurations, env);

        //app.UseEndpoints(endPoints =>
        //{
        //    endPoints.MapGrpcService<SahmieServices>();
        //});
    }
    #endregion

}