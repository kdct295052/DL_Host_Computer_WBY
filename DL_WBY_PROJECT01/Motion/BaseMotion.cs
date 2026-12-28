using DL_WBY_PROJECT01.Entity;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DL_WBY_PROJECT01.Motion
{
    public abstract class BaseMotion
    {
        public abstract ApiResult<List<string>> GetIp();
        public abstract ApiResult<string> OpenETH(string ipaddr);

    }
}
