using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using static 移动机器人上位机.COM_B;

namespace 移动机器人上位机
{
    public partial class Form_debug_PID : Form
    {
        public Form_debug_PID()
        {
            InitializeComponent();
        }

        private void Form_debug_PID_Load(object sender, EventArgs e)
        {

        }

        private void bt_设置P_Click(object sender, EventArgs e)
        {
            string p = "";
            p += comboBox_前缀.Text + "_set_P(";
            p += domainUpDown_设置P.Text;
            p += ");\r\n";

            Form_main.Text_script_insert(p);

            byte[] byteArray = System.Text.Encoding.Default.GetBytes(p);
            Com_B_send_pack(Role_em.Role_PC_USB, Role_em.Role_Robot, CMD_em.CMD_text, byteArray, byteArray.Length);
        }

        private void bt_设置I_Click(object sender, EventArgs e)
        {
            string p = "";
            p += comboBox_前缀.Text + "_set_I(";
            p += domainUpDown_设置I.Text;
            p += ");\r\n";

            Form_main.Text_script_insert(p);

            byte[] byteArray = System.Text.Encoding.Default.GetBytes(p);
            Com_B_send_pack(Role_em.Role_PC_USB, Role_em.Role_Robot, CMD_em.CMD_text, byteArray, byteArray.Length);
        }

        private void bt_设置D_Click(object sender, EventArgs e)
        {
            string p = "";
            p += comboBox_前缀.Text + "_set_D(";
            p += domainUpDown_设置D.Text;
            p += ");\r\n";

            Form_main.Text_script_insert(p);

            byte[] byteArray = System.Text.Encoding.Default.GetBytes(p);
            Com_B_send_pack(Role_em.Role_PC_USB, Role_em.Role_Robot, CMD_em.CMD_text, byteArray, byteArray.Length);
        }

        private void bt_设置目标_Click(object sender, EventArgs e)
        {
            string p = "";
            p += comboBox_前缀.Text + "_set_SPEED(";
            p += comboBox_设置目标.Text;
            p += ");\r\n";

            Form_main.Text_script_insert(p);

            byte[] byteArray = System.Text.Encoding.Default.GetBytes(p);
            Com_B_send_pack(Role_em.Role_PC_USB, Role_em.Role_Robot, CMD_em.CMD_text, byteArray, byteArray.Length);
        }
    }
}
