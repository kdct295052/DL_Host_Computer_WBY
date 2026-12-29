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
        public IntPtr phandle;
        public abstract ApiResult<List<string>> GetIp();
        public abstract ApiResult<bool> OpenETH(string ipaddr);
 
        public abstract ApiResult<bool> DisConnect();
        public abstract ApiResult<bool> Continuous_motion(int nAxis, int dir,string mode, string card);
        public abstract ApiResult<bool> Stop_motion(int nAxis, int mode);
        public abstract ApiResult<bool> SerLimmit(string Card);
        public abstract ApiResult<bool> GetInpit(int io, out bool on_off);
     

    }
}
