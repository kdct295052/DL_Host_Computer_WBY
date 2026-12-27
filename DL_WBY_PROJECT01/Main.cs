using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using DL_WBY_PROJECT01.Entity;
using DL_WBY_PROJECT01.Motion;
using Sunny.UI;
namespace DL_WBY_PROJECT01
{
    public partial class Main : UIForm
    {
        public BaseMotion motion;
        public Main()
        {
            InitializeComponent();
            motion = new Zmotion();
           ApiResult<List<string>> result = motion.GetIp();
           if (result.isSuccess)
           {
               foreach (var item in result.data)
               {
                    uiComboBox_IP.Items.Add(item);
               }
           }
           else
           {
               MessageBox.Show(result.message);
            }

        }
    }
}
