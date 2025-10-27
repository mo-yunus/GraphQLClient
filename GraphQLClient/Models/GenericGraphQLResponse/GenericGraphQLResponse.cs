using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace GraphQLClient.Models.GenericGraphQLWrapper
{
    public class GraphQLResponse<T>
    {
        public T Data { get; set; } = default!;
        public List<GraphQLError>? Errors { get; set; }
    }

    public class GraphQLError
    {
        public string Message { get; set; } = default!;
    }
}
