namespace Arkitektur.WebUI.Base
{
    public class BaseResult<T>
    {
        public T? Data { get; set; }

        public IEnumerable<object> Errors { get; set; }

        public bool IsSuccessful { get; set; }

        public bool IsFailure { get; set; }
    }
}
