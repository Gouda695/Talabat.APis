namespace Talabat.APis.Errors
{
	public class ApiValidationErrorResponce:ApiResponse
	{
        public List<string> Errors { get; set; }
        public ApiValidationErrorResponce():base(400)
        {
            Errors= new List<string>();
        }
    }
}
