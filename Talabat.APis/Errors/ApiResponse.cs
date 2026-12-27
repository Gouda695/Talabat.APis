namespace Talabat.APis.Errors
{
	public class ApiResponse
	{
		public int StatusCode { get; set; }
		public string? Message { get; set; }

		public ApiResponse(int staStatusCode, string? message=null) 
		{
			StatusCode=staStatusCode;
			Message=message?? GetDefaultMessageForStatusCode(staStatusCode);
		}
		private string? GetDefaultMessageForStatusCode(int statusCode) 
		{
			return statusCode switch
			{
				400 => "Bad Request",
				401 => "You Are not Authorized",
				404 => "Resource Not Found",
				500 => "Internal Server Error",
				_=>null
			};
			{
			
			}
		}
	}
}
