using cszmcaux;
using DL_WBY_PROJECT01.Entity;
using Sunny.UI;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DL_WBY_PROJECT01.Motion
{
    public class Zmotion: BaseMotion
    {
        public override ApiResult<List<string>> GetIp()
        {
            StringBuilder sb=new StringBuilder(1024);
          int a=  zmcaux.ZAux_SearchEthlist(sb,1024,1000);
            if (a == 0)
            {
                return ApiResult<List<string>>.Fail("未搜索到设备");
            }
            else {
             string result=   sb.ToString().Trim();
                if (result.Contains(" ")) { 
                return ApiResult<List<string>>.Success(result.Split(' ').ToList());
                }
                else
                {
                    return ApiResult<List<string>>.Success(new List<string> { result });
                }
            }
        }

        public override ApiResult<string> OpenETH(string ipaddr)
        {
            if (string.IsNullOrEmpty(ipaddr)) { 
            return ApiResult<string>.Fail("IP地址不能为空");


            }
          zmcaux.ZAux_OpenEth(ipaddr, out IntPtr phandle);
            if (phandle.ToString().Length != 0)
            {
                return ApiResult<string>.Success("创建成功");

            }
            else { 
            return ApiResult<string>.Fail("创建失败");
            }
          
        }
    }
}
