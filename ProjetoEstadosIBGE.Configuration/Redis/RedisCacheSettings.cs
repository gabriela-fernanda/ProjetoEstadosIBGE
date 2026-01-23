using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ProjetoEstadosIBGE.Configuration.Redis
{
    public class RedisCacheSettings
    {
        public int AbsoluteExpirationSeconds { get; init; }
        public int SlidingExpirationSeconds { get; init; }
    }
}
