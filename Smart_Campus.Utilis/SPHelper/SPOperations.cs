

namespace Smart_Campus.Utilis.SPHelper
{
    public class SPOperations
    {
        public object GetSPParams(string SP,object[] param)
        {
            return SP switch
            {
                "ChairmanServices" => new
                {
                    SPParams = "@UserId,@FirstName,@LastName,@Email,@PhoneNumber,@Operation",
                    Params = param
                },
                _ => ""
            };
        }
    }
}
