using cszmcaux;
using DL_WBY_PROJECT01.Entity;
using DL_WBY_PROJECT01.Helper;
using Sunny.UI;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.InteropServices;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using System.Windows.Forms.DataVisualization.Charting;

namespace DL_WBY_PROJECT01.Motion
{
    public class Zmotion : BaseMotion
    {
    
        //搜索IP
        public override ApiResult<List<string>> GetIp()
        {
            StringBuilder sb = new StringBuilder(1024);
            int a = zmcaux.ZAux_SearchEthlist(sb, 1024, 1000);
            if (a != 0|| sb.ToString().Trim().Length==0)
            {
                return ApiResult<List<string>>.Fail("未搜索到设备");
            }
            else
            {
                string result = sb.ToString().Trim();
                if (result.Contains(" "))
                {
                    return ApiResult<List<string>>.Success(result.Split(' ').ToList());
                }
                else
                {
                    return ApiResult<List<string>>.Success(new List<string> { result });
                }
            }
        }
  
        //连接IP
        public override ApiResult<bool> OpenETH(string ipaddr)
        {
            if (string.IsNullOrEmpty(ipaddr))
            {
                return ApiResult<bool>.Fail("IP地址不能为空");


            }
            int code=zmcaux.ZAux_OpenEth(ipaddr, out phandle);
            if (code==0&&phandle != IntPtr.Zero)
            {
                return ApiResult<bool>.Success();

            }
            else
            {
                return ApiResult<bool>.Fail("创建失败");
            }

        }

        public override ApiResult<bool> SerLimmit(string Card)
        {
            if (phandle == IntPtr.Zero)
            {
                return ApiResult<bool>.Fail("未连接到设备");
            }
            var result = SqlHelper.GetInstance().Queryable<LimitGomeConfig>().Where(x => x.card == Card).ToList();
            if (result.GroupBy(X => X.AxisNum).FirstOrDefault(X => X.Count() > 1) != null) {
                return ApiResult<bool>.Fail("轴号有误");
            
            }
            foreach (LimitGomeConfig item in result)
            {
                zmcaux.ZAux_Direct_SetInvertIn(phandle,item.ForwardLimitIo,1);
                zmcaux.ZAux_Direct_SetInvertIn(phandle,item.NegativeLimitIo,1);
                zmcaux.ZAux_Direct_SetInvertIn(phandle,item.HomeIo,1);
                zmcaux.ZAux_Direct_SetFwdIn(phandle, item.AxisNum, item.ForwardLimitIo);
                zmcaux.ZAux_Direct_SetRevIn(phandle, item.AxisNum, item.NegativeLimitIo);
                zmcaux.ZAux_Direct_SetDatumIn(phandle, item.AxisNum, item.HomeIo);
            }
            return ApiResult<bool>.Success(); 
        }

        public override ApiResult<bool> DisConnect()
        {
            if (phandle == IntPtr.Zero)
            {
                return ApiResult<bool>.Fail("不能为空");
            }
            int result = zmcaux.ZAux_Close(phandle);
            if (result != 0)
            {
                return ApiResult<bool>.Fail("关闭轴卡失败" + result);
            }
            phandle = IntPtr.Zero;
            return ApiResult<bool>.Success();
        }

    

        public override ApiResult<bool> Continuous_motion(int nAxis, int dir, string mode, string card)
        {
            if (phandle == IntPtr.Zero) {
                return ApiResult<bool>.Fail("未连接");
            }
            var result1 = SqlHelper.GetInstance().Queryable<LimitGomeConfig>().Where(x => x.card == card&&x.AxisNum==nAxis).First();
            var result2 = SqlHelper.GetInstance().Queryable<SpeedConfigEntity>().Where(x => x.Mode == mode && x.card == card).First();
            if(result1==null|| result2==null) {
                return ApiResult<bool>.Fail("未配置参数");
            }
            int[] errorcode = new int[] { 
            
             //设置轴参数
            //设置指定轴的轴类型。
            zmcaux.ZAux_Direct_SetAtype(phandle, nAxis, result1.AxisType),
            //zmcaux.ZAux_Direct_SetAtype(phandle, nAxis, 1),
            //设置脉冲当量（units）    
            zmcaux.ZAux_Direct_SetUnits(phandle, nAxis, result1.PulseNum),
            //设置轴起始速度，单位为 units/s
            zmcaux.ZAux_Direct_SetLspeed(phandle, nAxis, result2.TextBox_lspeed),
            //设置轴速度，单位为 units/s               
            zmcaux.ZAux_Direct_SetSpeed(phandle, nAxis, result2.TextBox_speed),
            //设置加速度，单位为 units                
            zmcaux.ZAux_Direct_SetAccel(phandle, nAxis, result2.TextBox_accel),
            zmcaux.ZAux_Direct_SetDecel(phandle, nAxis, result2.TextBox_decel),
            //设置 S 曲线设置。0-梯形加减            
            zmcaux.ZAux_Direct_SetSramp(phandle, nAxis, result2.TextBox_sramp),
            zmcaux.ZAux_Direct_SetFastDec(phandle, nAxis, result2.TextBox_fast),
            //连续运动
            zmcaux.ZAux_Direct_Single_Vmove(phandle, nAxis, dir)


        };
            var result = errorcode.FirstOrDefault(X => X != 0);
            if (result != 0)
            {
                return ApiResult<bool>.Fail("轴卡错误" + result);
            }
            return ApiResult<bool>.Success();
        }

        public override ApiResult<bool> Stop_motion(int nAxis, int mode)
        {

            //            参数名 描述
            //handle 连接标识。 
            //iaxis 轴号。 
            //imode
            //模式： 
            //0 （缺省）取消当前运动
            //1  取消缓冲的运动
            //2  取消当前运动和缓冲运动
            //3  立即中断脉冲发送
         int result=   zmcaux.ZAux_Direct_Single_Cancel(phandle, nAxis, mode);
            if (result != 0) {
                return ApiResult<bool>.Fail("停止错误" + result);
            }
            return ApiResult<bool>.Success();

        }

        public override ApiResult<bool> GetInpit(int io, out bool on_off)
        {
            on_off = false;
            if (phandle == IntPtr.Zero) { 
            return ApiResult<bool>.Fail("未连接");
            }
             uint a=0;
          int code=  zmcaux.ZAux_Direct_GetIn(phandle, io, ref a);
            if (code != 0) {
                return ApiResult<bool>.Fail("轴卡错误"+code);
            }
            on_off=a==1 ? true : false;
            return ApiResult<bool>.Success();
        }
    }
}
