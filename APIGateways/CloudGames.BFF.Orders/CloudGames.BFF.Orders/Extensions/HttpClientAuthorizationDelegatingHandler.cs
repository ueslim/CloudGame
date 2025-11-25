namespace CloudGames.BFF.Orders.Extensions
{
    public class HttpClientAuthorizationDelegatingHandler : DelegatingHandler
    {
        protected override async Task<HttpResponseMessage> SendAsync(HttpRequestMessage request, CancellationToken cancellationToken)
        {
            //var authorizationHeader = _aspNetUser.GetHttpContext().Request.Headers["Authorization"];

            //if (!string.IsNullOrEmpty(authorizationHeader))
            //{
            //    request.Headers.Add("Authorization", new List<string>() { authorizationHeader });
            //}

            //var token = _aspNetUser.GetUserToken();

            //if (token != null)
            //{
            //    request.Headers.Authorization = new AuthenticationHeaderValue("Bearer", token);
            //}

            return await base.SendAsync(request, cancellationToken);
        }
    }
}