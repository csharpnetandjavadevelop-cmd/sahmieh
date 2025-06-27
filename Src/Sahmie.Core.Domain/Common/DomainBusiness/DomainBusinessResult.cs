namespace CompletionInfo.Core.Domain.Common.DomainBusiness
{

    public class DomainBusinessResult
    {
        public List<DomainBusinessError> Errors { get; } = new();
        public bool IsSuccess => Errors.Count == 0;
        public DomainBusinessError? FirstError => Errors.FirstOrDefault();

        public void AddError(DomainBusinessError error) => Errors.Add(error);
        public void AddError(string message, params string[] parameters)
            => Errors.Add(new DomainBusinessError(message, parameters));
    }

    public class DomainBusinessResult<T> : DomainBusinessResult
    {
        public T? Result { get; }

        public DomainBusinessResult(T result)
        {
            Result = result;
        }

        public DomainBusinessResult() { }
    }
}
