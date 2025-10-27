using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace GraphQLClient.Auth
{
    public interface IAuthProvider
    {
        void BasicAuth(string tokenId, string token);
    }
}
