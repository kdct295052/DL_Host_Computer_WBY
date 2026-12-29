using cszmcaux;
using DL_WBY_PROJECT01.Entity;
using DL_WBY_PROJECT01.Helper;
using DL_WBY_PROJECT01.Motion;
using SqlSugar;
using Sunny.UI;
using System;
using System.Collections;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Diagnostics;
using System.Drawing;
using System.Linq;
using System.Runtime.InteropServices;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using System.Windows.Forms.DataVisualization.Charting;
using static System.Windows.Forms.VisualStyles.VisualStyleElement.Button;
namespace DL_WBY_PROJECT01
{
    public partial class Main : UIForm
    {
        public Dictionary<string, int> dn;
        public BaseMotion motion;
        public Main()
        {
            InitializeComponent();
            #region
            motion = new Zmotion();
            ApiResult<List<string>> result = motion.GetIp();
            dn = new Dictionary<string, int>();
            dn.Add("x", 0);
            dn.Add("y", 1);
            dn.Add("z", 3);

            if (result.isSuccess)
            {
                //foreach (var item in result.data)
                //{
                //    uiComboBox_IP.Items.Add(item);
                //}
                uiComboBox_IP.DataSource = result.data;
            }
            else
            {
                MessageBox.Show(result.message);
            }
            #endregion
            #region
            LimitGomeConfig();
            SpeedConfigEntity();
            #endregion

        }

        private void SpeedConfigEntity()
        {
            List<SpeedConfigEntity> list = SqlHelper.GetInstance().Queryable<SpeedConfigEntity>().Where(it => it.card == getbrand()).ToList();
            if (list.Count > 0)
            {
                Debug.WriteLine(list);
            }
            var a = list.GroupBy(X => X.Mode).FirstOrDefault(X => X.Count() > 1);
            if (a != null)
            {
                UIMessageBox.Show("轴号重复");
                return;
            }
            WriteDataToUISpeed(uiGroupBox_MotionParam1, list.FirstOrDefault(X => X.Mode == "慢速"));
            WriteDataToUISpeed(uiGroupBox_MotionParam2, list.FirstOrDefault(X => X.Mode == "中速"));
            WriteDataToUISpeed(uiGroupBox_MotionParam3, list.FirstOrDefault(X => X.Mode == "快速"));


        }

        private void WriteDataToUISpeed(UIGroupBox uiGroupBox, SpeedConfigEntity list)
        {
            if (list == null) return;

            foreach (var item in uiGroupBox.Controls.OfType<UITextBox>())
            {
                switch (item.Tag)
                {
                    case "TextBox_lspeed":
                        item.Text = list.TextBox_lspeed.ToString();
                        break;
                    case "TextBox_speed":
                        item.Text = list.TextBox_speed.ToString();
                        break;
                    case "TextBox_accel":
                        item.Text = list.TextBox_accel.ToString();
                        break;
                    case "TextBox_decel":
                        item.Text = list.TextBox_decel.ToString();
                        break;
                    case "TextBox_sramp":
                        item.Text = list.TextBox_sramp.ToString();
                        break;
                    case "TextBox_fast":
                        item.Text = list.TextBox_fast.ToString();
                        break;
                }
            }
        }
        #region 初始化数据
        //初始化Limit数据
        private void LimitGomeConfig()
        {
            List<LimitGomeConfig> list = SqlHelper.GetInstance().Queryable<LimitGomeConfig>().Where(it => it.card == getbrand()).ToList();
            if (list.Count > 0)
            {
                Debug.WriteLine(list);
            }
            var a = list.GroupBy(X => X.AxisNum).FirstOrDefault(X => X.Count() > 1);
            if (a != null)
            {
                UIMessageBox.Show("轴号重复");
                return;
            }
            WriteDataToUI(uiGroupBox_AxisX, list.FirstOrDefault(X => X.AxisNum == 0));
            WriteDataToUI(uiGroupBox_AxisY, list.FirstOrDefault(X => X.AxisNum == 1));
            WriteDataToUI(uiGroupBox_AxisZ, list.FirstOrDefault(X => X.AxisNum == 3));

        }
        #endregion
        //从数据库写入页面
        private void WriteDataToUI(UIGroupBox uiGroupBox_AxisX, LimitGomeConfig limitGomeConfig)
        {
            if (limitGomeConfig == null) { return; }
            foreach (var item in uiGroupBox_AxisX.Controls.OfType<UITextBox>())
            {
                switch (item.Tag)
                {
                    case "axisNum":
                        item.Text = limitGomeConfig.AxisNum.ToString();
                        break;
                    case "pilseNum":
                        item.Text = limitGomeConfig.PulseNum.ToString();
                        break;
                    case "forwardlimitIo":
                        item.Text = limitGomeConfig.ForwardLimitIo.ToString();
                        break;
                    case "homeIo":
                        item.Text = limitGomeConfig.HomeIo.ToString();
                        break;
                    case "negativeLimitIo":
                        item.Text = limitGomeConfig.NegativeLimitIo.ToString();
                        break;
                    case "axisType":
                        item.Text = limitGomeConfig.AxisType.ToString();
                        break;
                }
            }
            foreach (var item in uiGroupBox_AxisX.Controls.OfType<UICheckBox>())
            {
                switch (item.Tag)
                {
                    case "fowardReversed":
                        item.Checked = limitGomeConfig.ForwardReversed;
                        break;
                    case "homeReversed":
                        item.Checked = limitGomeConfig.HomeReversed;
                        break;
                    case "negativeReversed":
                        item.Checked = limitGomeConfig.NegativeReversed;
                        break;


                }
            }
        }

        private void uiButton_Connect_Click(object sender, EventArgs e)
        {
            if (uiComboBox_IP.Text.IsNullOrEmpty())
            {
                MessageBox.Show("请选择IP地址");
                return;
            }
            ApiResult<bool> result = motion.OpenETH(uiComboBox_IP.SelectedItem.ToString());
            if (result.isSuccess)
            {
                MessageBox.Show("连接成功");
                toolStripStatusLabel1.BackColor = Color.Green;
                motion.SerLimmit(getbrand());
                timer1.Interval = 100;   // 100ms 轮询一次
                timer1.Start();
            }
            else
            {
                MessageBox.Show(result.message);
            }
        }

        private void uiButton_Return_Origin_Click(object sender, EventArgs e)
        {
            //LimitGomeConfig lcm= new LimitGomeConfig();
            //lcm.Id= 1;

            //SqlHelper.GetInstance().Insertable(lcm).ExecuteCommand();//测试插入数据库

            //    SqlHelper.GetInstance().Deleteable(lcm).ExecuteCommand();
            //  SqlHelper.GetInstance().Deleteable(new LimitGomeConfig { Id = 2 }).ExecuteCommand();
        }
        //保存轴参数
        #region 写入数据库
        private void uiButton_SaveAxisParam_Click(object sender, EventArgs e)
        {
            LimitGomeConfig lgc1 = new LimitGomeConfig() { AxisNum = 0 };
            LimitGomeConfig lgc2 = new LimitGomeConfig() { AxisNum = 1 };
            LimitGomeConfig lgc3 = new LimitGomeConfig() { AxisNum = 3 };
            string Msg;
            if (TryReadDataFromUI(uiGroupBox_AxisX, lgc1, out Msg) &&
              TryReadDataFromUI(uiGroupBox_AxisY, lgc2, out Msg) &&
              TryReadDataFromUI(uiGroupBox_AxisZ, lgc3, out Msg))
            {
                UIMessageBox.Show("写入成功");
            }
            else
            {
                UIMessageBox.Show(Msg);
            }
        }

        private bool TryReadDataFromUI(UIGroupBox uiGroupBox_Axis, LimitGomeConfig lgc, out string msg)
        {
            msg = string.Empty;
            try
            {

                lgc.card = getbrand();
                foreach (var item in uiGroupBox_Axis.Controls.OfType<UITextBox>())
                {
                    switch (item.Tag)
                    {
                        case "axisNum":
                            lgc.AxisNum = Convert.ToInt32(item.Text);
                            break;
                        case "pilseNum":
                            lgc.PulseNum = Convert.ToInt32(item.Text);
                            break;
                        case "forwardlimitIo":
                            lgc.ForwardLimitIo = Convert.ToInt32(item.Text);
                            break;
                        case "homeIo":
                            lgc.HomeIo = Convert.ToInt32(item.Text);
                            break;
                        case "negativeLimitIo":
                            lgc.NegativeLimitIo = Convert.ToInt32(item.Text);
                            break;
                        case "axisType":
                            lgc.AxisType = Convert.ToInt32(item.Text);
                            break;
                    }
                }
                foreach (var item in uiGroupBox_Axis.Controls.OfType<UICheckBox>())
                {
                    switch (item.Tag)
                    {
                        case "fowardReversed":
                            lgc.ForwardReversed = item.Checked;
                            break;
                        case "homeReversed":
                            lgc.HomeReversed = item.Checked;
                            break;
                        case "negativeReversed":
                            lgc.NegativeReversed = item.Checked;
                            break;


                    }
                }
                var exist = SqlHelper.GetInstance().Queryable<LimitGomeConfig>()
                              .Where(x => x.AxisNum == lgc.AxisNum && x.card == lgc.card)
                              .First();
                if (exist == null)
                {
                    SqlHelper.GetInstance().Insertable<LimitGomeConfig>(lgc).ExecuteCommand();
                }
                else
                {
                    SqlHelper.GetInstance().Updateable<LimitGomeConfig>(lgc).Where(X => X.Id == exist.Id).ExecuteCommand();
                }
                return true;
            }
            catch (Exception)
            {

                return false;
            }
        }

        private string getbrand()
        {
            return uiRadioButton_Card1.Checked ? "ZMC204" : "ZMC304";
        }
        #endregion

        private void uiButton_SaveMotionParam_Click(object sender, EventArgs e)
        {
            SpeedConfigEntity SpeedConfigEntity1 = new SpeedConfigEntity() { Mode = "慢速" };
            SpeedConfigEntity SpeedConfigEntity2 = new SpeedConfigEntity() { Mode = "中速" };
            SpeedConfigEntity SpeedConfigEntity3 = new SpeedConfigEntity() { Mode = "快速" };
            string Msg;

            try
            {
                SqlHelper.GetInstance().BeginTran();
                savespeed(uiGroupBox_MotionParam1, SpeedConfigEntity1, out Msg);
                savespeed(uiGroupBox_MotionParam2, SpeedConfigEntity2, out Msg);
                savespeed(uiGroupBox_MotionParam3, SpeedConfigEntity3, out Msg);
                SqlHelper.GetInstance().CommitTran();
            }
            catch (Exception ex)
            {

                SqlHelper.GetInstance().RollbackTran();
                UIMessageBox.Show("保存失败：" + ex.Message);
            }
        }

        private bool savespeed(UIGroupBox uiGroupBox_MotionParam, SpeedConfigEntity speedConfigEntity, out string msg)
        {
            msg = string.Empty;


            foreach (var item in uiGroupBox_MotionParam.Controls.OfType<UITextBox>())
            {
                switch (item.Tag)
                {
                    case "TextBox_lspeed":
                        speedConfigEntity.TextBox_lspeed = Convert.ToInt32(item.Text);
                        break;
                    case "TextBox_speed":
                        speedConfigEntity.TextBox_speed = Convert.ToInt32(item.Text);
                        break;
                    case "TextBox_accel":
                        speedConfigEntity.TextBox_accel = Convert.ToInt32(item.Text);
                        break;
                    case "TextBox_decel":
                        speedConfigEntity.TextBox_decel = Convert.ToInt32(item.Text);
                        break;
                    case "TextBox_sramp":
                        speedConfigEntity.TextBox_sramp = Convert.ToInt32(item.Text);
                        break;
                    case "TextBox_fast":
                        speedConfigEntity.TextBox_fast = Convert.ToInt32(item.Text);
                        break;
                }
            }
            speedConfigEntity.card = getbrand();
            var exist = SqlHelper.GetInstance().Queryable<SpeedConfigEntity>().Where(x => x.Mode == speedConfigEntity.Mode && x.card == speedConfigEntity.card).First();
            if (exist == null)
            {
                SqlHelper.GetInstance().Insertable<SpeedConfigEntity>(speedConfigEntity).ExecuteCommand();
            }
            else
            {
                SqlHelper.GetInstance().Updateable<SpeedConfigEntity>(speedConfigEntity).Where(x => x.Id == exist.Id).ExecuteCommand();
            }
            return true;
        }

        private void Main_FormClosed(object sender, FormClosedEventArgs e)
        {
            motion.DisConnect();
        }

        private void uiImageButton_Up_MouseDown(object sender, MouseEventArgs e)
        {
            UIImageButton ubtn = sender as UIImageButton;
            string[] a = ubtn.Tag.ToString().Split(',');

            ApiResult<bool> ap = motion.Continuous_motion(dn[a[0]], Convert.ToInt32(a[1]), GetSpeedModel(), getbrand());
            Debug.WriteLine(ap.message);

        }

        private string GetSpeedModel()
        {
            if (uiRadioButton_LowSpeed.Checked)
            {
                return uiRadioButton_LowSpeed.Text;
            }
            else if (uiRadioButton_MidSpeed.Checked)
            {
                return uiRadioButton_MidSpeed.Text;
            }
            else
            {
                return uiRadioButton_HighSpeed.Text;
            }
        }

        private void uiImageButton_Up_MouseUp(object sender, MouseEventArgs e)
        {
            UIImageButton ubtn = sender as UIImageButton;
            string[] a = ubtn.Tag.ToString().Split(',');

            motion.Stop_motion(dn[a[0]], 0);
        }

        private void timer1_Tick(object sender, EventArgs e)
        {
            if (motion.phandle != IntPtr.Zero)
            {
                foreach (var item in uiGroupBox_IoAxisSafety.Controls.OfType<UILabel>())
                {
                    if (item.Tag != null)
                    {
                        try
                        {
                           int io= Convert.ToInt32(item.Tag.ToString());
                            //拿到从Tag 的IO值
                            motion.GetInpit(io, out bool on_off);
                            if (on_off)
                            {
                                item.BackColor = Color.Green;
                            }
                            else {
                                item.BackColor = Color.Red;
                            }
                        }
                        catch (Exception)
                        {

                            Debug.WriteLine("转换失败");
                        }
                    }
                }
            }
        }
    }
}

