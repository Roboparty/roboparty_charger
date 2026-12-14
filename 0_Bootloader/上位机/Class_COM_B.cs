using Emgu.CV.Flann;
using Microsoft.VisualBasic.Logging;
using OpenCL.Net;
using ScottPlot.Colormaps;
using System;
using System.Collections.Generic;
using System.Drawing;
using System.IO;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using static OpenTK.Graphics.OpenGL.GL;
using static System.Runtime.InteropServices.JavaScript.JSType;
using static 移动机器人上位机.COM_B;

namespace 移动机器人上位机
{
    internal class COM_B
    {
        public const int BIT0 = 0x00000001;
        public const int BIT1 = 0x00000002;
        public const int BIT2 = 0x00000004;
        public const int BIT3 = 0x00000008;
        public const int BIT4 = 0x00000010;
        public const int BIT5 = 0x00000020;
        public const int BIT6 = 0x00000040;
        public const int BIT7 = 0x00000080;

        public const int BIT8  = 0x00000100;
        public const int BIT9  = 0x00000200;
        public const int BIT10 = 0x00000400;
        public const int BIT11 = 0x00000800;
        public const int BIT12 = 0x00001000;
        public const int BIT13 = 0x00002000;
        public const int BIT14 = 0x00004000;
        public const int BIT15 = 0x00008000;

        public const int BIT16 = 0x00010000;
        public const int BIT17 = 0x00020000;
        public const int BIT18 = 0x00040000;
        public const int BIT19 = 0x00080000;
        public const int BIT20 = 0x00100000;
        public const int BIT21 = 0x00200000;
        public const int BIT22 = 0x00400000;
        public const int BIT23 = 0x00800000;

        public const int BIT24 = 0x01000000;
        public const int BIT25 = 0x02000000;
        public const int BIT26 = 0x04000000;
        public const int BIT27 = 0x08000000;
        public const int BIT28 = 0x10000000;
        public const int BIT29 = 0x20000000;
        public const int BIT30 = 0x40000000;
        public const uint BIT31 = 0x80000000;

        /* 帧类型定义 */
        public enum RES_em
        {
            RES_Ok              = 0x00,     // 通信成功
            RES_No_Begin        = 0x01,     // 通信失败，检测不到帧头
            RES_Crc_Err         = 0x02,     // 通信失败，CRC校验失败
            RES_Data_Err        = 0x03,     // 通信失败，数据有误
            RES_IO_Err          = 0x04,	    // IO操作错误
            RES_no_permission   = 0x05,     // 没有权限

            RES_short_length    = 0xf0,	    // 本帧长度不够

            RES_default         = 0xff,	    // 不回复
        };

        /* 帧类型定义 */
        public enum CMD_em
        {
            CMD_NAK             = 0x00AB,   // 通用no应答指令
            CMD_ACK             = 0x00AC,   // 通用应答指令

            CMD_AskDevInfo      = 0x0000,   // 询问设备信息
            CMD_RspAskDevInfo   = 0x8000,   // 回复设备信息帧

            CMD_AskSta          = 0x0001,   // 询问状态帧
            CMD_RspAskSta       = 0x8001,   // 回复状态帧

            CMD_Set             = 0x0002,   // 设置及操作指令
            CMD_RT_set          = 0x0003,   // 实时操作指令


            /* GUI */
            CMD_GUI             = 0x00E0,   // GUI

            /* OTA */
            CMD_OTA_Begin       = 0x00A0,   // 蓝牙设备发出的OTA 开始
            CMD_OTA_data        = 0x00A1,   // 蓝牙设备发出的OTA ing
            CMD_OTA_End         = 0x00A2,   // 蓝牙设备发出的OTA 结束

            CMD_Upgrade_Begin   = 0x00B0,   // 机器人主机升级 开始
            CMD_Upgrade_data    = 0x00B1,   // 机器人主机升级 ing
            CMD_Upgrade_End     = 0x00B2,   // 机器人主机升级 结束

            /* 文本指令 */
            CMD_text            = 0x00F7,   // 文本指令

            /* debug */
            CMD_debug_text      = 0x00FA,   //
            CMD_debug_chart     = 0x00FB,	//

        };

        /* 单帧通信 结构体 */
        public struct Com_B_pack_t
        {
            /* 数据包 */
            public int Len;       // 数据包长度，从包头到校验的字节长度
            public Role_em Role_TX;  // 发送方
            public Role_em Role_RX;  // 接收方
            public CMD_em CMD;       // 命令字
            public int CRC_RX;        // 收到的校验码
            public int CRC_calcu; // 计算出的校验码

            /* ACK次数 */
            public int ACK_count; //
            public int NACK_count; //

            public int Seq_RspAskDevInfo;

            public int count;
        };

        public enum Role_em
        {
            Role_Robot          = 0x01,   // 机器人主机

            Role_Screen         = 0x02, // 屏幕

            Role_Remote_1       = 0x04,   // 遥控器
            Role_Remote_2       = 0x05,   // 遥控器
            Role_Remote_3       = 0x06,   // 遥控器

            Role_Phone_bt       = 0x07,  // 手机APP
            Role_Phone_WiFi     = 0x08, // 手机APP_wifi
            Role_PC_USB         = 0x09, // 电脑
            Role_PC_BLE         = 0x0A, // 电脑蓝牙
            Role_PC_Server      = 0x0B, // 云端服务器


            Role_broadcast      = 0x0F, // 广播
        }


        public static Com_B_pack_t Com_B_pack;
        public static string Robot_Master_HardInfo = "";
        public static int Robot_Master_Version_major, Robot_Master_Version_minor, Robot_Master_Version_patch;
        public static string Screen_HardInfo = "";
        public static string Screen_AI_HardInfo = "";

        /* debug文本 */
        public static int debug_len = 1000;
        public static string[] debug_text;

        /* debug折线图数据 */
        public static double[,] chart_line_data1;
        public static double[,] chart_line_data2;
        public static double[,] chart_line_data3;
        public static double[,] chart_line_data4;

        public static void COM_B_init()
        {
            int i;

            /* debug文本 */
            debug_text = new string[debug_len];
            for (i = 0; i < debug_len; i++)
            {
                debug_text[i] = "";
            }

            /* 初始化折线图数据点数组 */
            chart_line_data1 = new double[debug_len, 2];
            chart_line_data2 = new double[debug_len, 2];
            chart_line_data3 = new double[debug_len, 2];
            chart_line_data4 = new double[debug_len, 2];
            for (i = 0; i < debug_len; i++)
            {
                chart_line_data1[i, 0] = i; // X 轴数据
                chart_line_data1[i, 1] = Math.Sin(i * 0.01 * 2 * Math.PI); // Y 轴数据

                chart_line_data2[i, 0] = i; // X 轴数据
                chart_line_data2[i, 1] = Math.Cos(i * 0.01 * 2 * Math.PI); // Y 轴数据

                chart_line_data3[i, 0] = i; // X 轴数据
                chart_line_data3[i, 1] = Math.Sin(i * 0.01 * 4 * Math.PI); // Y 轴数据

                chart_line_data4[i, 0] = i; // X 轴数据
                chart_line_data4[i, 1] = Math.Cos(i * 0.01 * 4 * Math.PI); // Y 轴数据
            }
        }

        /***********************************************************************
        * 折线图数据添加
        ***********************************************************************/
        public static void chart_line_add_point(double num1, double num2, double num3, double num4)
        {
            // 将数据点向左移动一个单位
            for (int i = 0; i < debug_len - 1; i++)
            {
                chart_line_data1[i, 1] = chart_line_data1[i + 1, 1];
                chart_line_data2[i, 1] = chart_line_data2[i + 1, 1];
                chart_line_data3[i, 1] = chart_line_data3[i + 1, 1];
                chart_line_data4[i, 1] = chart_line_data4[i + 1, 1];
            }

            // 在末尾添加新的数据点
            chart_line_data1[debug_len - 1, 1] = num1;
            chart_line_data2[debug_len - 1, 1] = num2;
            chart_line_data3[debug_len - 1, 1] = num3;
            chart_line_data4[debug_len - 1, 1] = num4;
        }

        public static int Com_B_ACK_count()
        {
            return Com_B_pack.ACK_count;
        }

        public static int Com_B_NACK_count()
        {
            return Com_B_pack.NACK_count;
        }

        /************************************************************************************************************
         * 通信打包
         * *********************************************************************************************************/
        /***********************************************************************
        * 发送操作
        ***********************************************************************/
        static byte[] Send_arr = null;
        static int Send_arr_n = 0;

        static void Send_arr_clean()
        {
            Send_arr = new byte[10240];
            Send_arr_n = 0;
        }

        static void Send_arr_add(byte ch)
        {
            Send_arr[Send_arr_n] = ch;
            Send_arr_n++;
        }


        /***********************************************************************************
         * 发送数据帧
         * Role_RX：接收方
         * CMD：    指令
         * data：   数据
         * data_len：有效长度
         ***********************************************************************************/
        public static byte[] Com_B_send_pack(CMD_em CMD, byte[] data, int data_len)
        {
            /* 清空缓存区 */
            Send_arr_clean();

            /* 帧头 */
            Send_arr_add(0xAE);
            Send_arr_add(0xB0);

            /* LEN */
            int len = data_len + 8;
            Send_arr_add((byte)(len >> 8)); // 帧头2 + LEN2 + CMD2 + 数据n + 校验2
            Send_arr_add((byte)len);

            /* 命令字 */
            int cmd_int = (int)CMD;
            Send_arr_add((byte)(cmd_int >> 8));
            Send_arr_add((byte)cmd_int);

            /* 数据 */
            UInt16 i;
            for (i = 0; i < data_len; i++)
            {
                Send_arr_add(data[i]);
            }

            /* 校验 */
            //int Check = Cal_CheckSum(Send_arr, Send_arr_n);
            int Check = CRC.CRC16_Modbus(Send_arr, Send_arr_n);
            Send_arr_add((byte)(Check >> 8));
            Send_arr_add((byte)Check);

            /* 发送 */
            Form_main.form_main.my_serial_send(Send_arr, 0, Send_arr_n);

            // 返回
            byte[] pack = new byte[Send_arr_n];
            Array.Copy(Send_arr, 0, pack, 0, Send_arr_n);
            return pack;

        }

        public static byte[] Com_B_send_pack(Role_em Role_TX, Role_em Role_RX, CMD_em CMD, byte[] data, int data_len)
        {
            /* 清空缓存区 */
            Send_arr_clean();

            /* 帧头 */
            Send_arr_add(0xAE);
            Send_arr_add(0xB0);

            /* LEN */
            int len = data_len + 10;
            Send_arr_add((byte)(len >> 8)); // 帧头2 + LEN2 + 方向2 + CMD2 + 数据n + 校验2
            Send_arr_add((byte)len);

            /* 报文方向 */
            Send_arr_add((byte)Role_TX);
            Send_arr_add((byte)Role_RX);

            /* 命令字 */
            int cmd_int = (int)CMD;
            Send_arr_add((byte)(cmd_int >> 8));
            Send_arr_add((byte)cmd_int);

            /* 数据 */
            UInt16 i;
            for (i = 0; i < data_len; i++)
            {
                Send_arr_add(data[i]);
            }

            /* 校验 */
            //int Check = Cal_CheckSum(Send_arr, Send_arr_n);
            int Check = CRC.CRC16_Modbus(Send_arr, Send_arr_n);
            Send_arr_add((byte)(Check >> 8));
            Send_arr_add((byte)Check);

            /* 发送 */
            Form_main.form_main.my_serial_send(Send_arr, 0, Send_arr_n);

            // 返回
            byte[] pack = new byte[Send_arr_n];
            Array.Copy(Send_arr, 0, pack, 0, Send_arr_n);
            return pack;
        }


        /***********************************************************************
         * 发送ACK帧
         ***********************************************************************/
        public static void Com_B_send_ACK(Role_em Role_TX, Role_em Role_RX, CMD_em CMD, int num, int crc)
        {
            byte[] data = new byte[6];

            /* 回复的帧类型 */
            data[0] = (byte)CMD;

            /* 升级帧编号 */
            data[1] = (byte)(num >> 8);
            data[2] = (byte)(num);

            /* crc */
            data[3] = (byte)(Com_B_pack.CRC_calcu >> 8);
            data[4] = (byte)(Com_B_pack.CRC_calcu);

            /* 发送 */
            Com_B_send_pack(Role_TX, Role_RX, CMD_em.CMD_ACK, data, 5);
        }

        /***********************************************************************
         * 发送NACK帧
         ***********************************************************************/
        public static void Com_B_send_NACK(Role_em Role_TX, Role_em Role_RX, CMD_em CMD, RES_em res, int num, int crc)
        {
            byte[] data = new byte[6];

            /* 回复的帧类型 */
            data[0] = (byte)CMD;

            /* 错误类型 */
            data[1] = (byte)res;

            /* 升级帧编号 */
            data[2] = (byte)(num >> 8);
            data[3] = (byte)(num);

            /* crc */
            data[4] = (byte)(Com_B_pack.CRC_calcu >> 8);
            data[5] = (byte)(Com_B_pack.CRC_calcu);

            /* 发送 */
            Com_B_send_pack(Role_TX, Role_TX, CMD_em.CMD_NAK, data, 6);
        }

        /***********************************************************************************
         * 发送数据帧 and 等待ACK
         ***********************************************************************************/
        public static int Com_B_send_pack_wait_ack(CMD_em CMD, byte[] data, int data_len, int time_interval, int time_out)
        {
            time_out = time_out / 10;
            time_interval = time_interval / 10;

            int times = 0;
            int Err_count = 0;
            int ACK_count;
            int NACK_count;

            Begin:
            /* 发送数据帧 */
            Com_B_send_pack(CMD, data, data_len);

            ACK_count = Com_B_ACK_count();
            NACK_count = Com_B_NACK_count();

            /* 等待ACK */
            while (true)
            {
                times += 1;

                if (ACK_count != Com_B_ACK_count())    // 发送成功，退出
                {
                    goto End;
                }

                if (NACK_count != Com_B_NACK_count())    // 发送失败，重试
                {
                    Err_count++;
                    if (Err_count > 10)                         // 错误太多
                    {
                        return -2;
                    }
                    else
                    {
                        goto Begin;
                    }
                }

                if (times % time_interval == time_interval - 1) // 一段时间无响应，重试
                {
                    goto Begin;
                }

                if (times > time_out)                           // 超时，退出
                {
                    return -1;
                }

                /* 间隔 */
                Thread.Sleep(10);
            }

            End:
            return 0;
        }

        /***********************************************************************************
         * 发送数据帧 and 等待ACK
         ***********************************************************************************/
        public static int Com_B_send_pack_wait_ack(Role_em Role_TX, Role_em Role_RX, CMD_em CMD, byte[] data, int data_len, int time_interval, int time_out)
        {
            time_out = time_out / 10;
            time_interval = time_interval / 10;

            int times = 0;
            int Err_count = 0;
            int ACK_count;
            int NACK_count;

Begin:
            /* 发送数据帧 */
            Com_B_send_pack(Role_TX, Role_RX, CMD, data, data_len);

            ACK_count = Com_B_ACK_count();
            NACK_count = Com_B_NACK_count();

            /* 等待ACK */
            while (true)
            {
                times+=1;

                if (ACK_count != Com_B_ACK_count())    // 发送成功，退出
                {
                    goto End;
                }

                if (NACK_count != Com_B_NACK_count())    // 发送失败，重试
                {
                    Err_count++;
                    if (Err_count > 10)                         // 错误太多
                    {
                        return -2;
                    }
                    else
                    { 
                        goto Begin;
                    }
                }

                if (times % time_interval == time_interval-1) // 一段时间无响应，重试
                {
                    goto Begin;
                }

                if (times > time_out)                           // 超时，退出
                {
                    return -1;
                }

                /* 间隔 */
                Thread.Sleep(10);
            }

End:
            return 0;
        }

        /**********************************************************************
        * 寻找 开始标志
        **********************************************************************/
        public static int Com_B_FindPackBegin(byte[] data, int len)
        {
            int i;

            for (i = 0; i < len; i++)
            {
                if (data[i] == 0xae && data[i + 1] == 0xb0)
                {
                    return i;
                }
            }
            return -1;
        }

        public static RES_em Com_B_Analyze(byte[] rec_data, int len)
        {
            byte[] frame = new byte[10240];
            byte[] ACK_data = new byte[2];
            RES_em res = RES_em.RES_Ok;

            int begin;
            int i;

            //printf("Bt Rec a pack (at %s)\r\n", Time_print( GetTime_s() ));

            /* 寻找 开始标志 与 结束标志 */
            begin = Com_B_FindPackBegin(rec_data, len);
            if (begin > -1)  // 找到 开始标志 与 结束标志
            {
                for (i = 0; i < len- begin; i++)
                {
                    frame[i] = rec_data[i + begin];
                }

                /* 长度 */
                Com_B_pack.Len = (int)(frame[2] << 8 | frame[3]);

                /* 长度是否合法 */
                if (Com_B_pack.Len > 2000)
                {
                    /* 一帧解析完毕，销毁帧头 */
                    rec_data[begin + 0] = 0;
                    rec_data[begin + 1] = 0;
                    return RES_em.RES_default;
                }

                if (rec_data.Length <= Com_B_pack.Len + 10)
                {
                    //return RES_em.RES_short_length;
                }

                /* 报文方向 */
                Com_B_pack.Role_TX = (Role_em)(frame[4]);
                Com_B_pack.Role_RX = (Role_em)(frame[5]);

                /* CMD */
                Com_B_pack.CMD = (CMD_em)(frame[6]<<8 | frame[7]);

                /* 校验 */
                Com_B_pack.CRC_RX = frame[Com_B_pack.Len - 2] << 8 | frame[Com_B_pack.Len - 1];
                Com_B_pack.CRC_calcu = CRC.CRC16_Modbus(frame, Com_B_pack.Len - 2);

                if (Com_B_pack.CRC_calcu != Com_B_pack.CRC_RX)  // 校验 不正确
                {
                    //printf("Com_B CRC Err, %d != %d\r\n", Com_B_pack.CRC_RX, Com_B_pack.CRC_calcu);
                    /* 发送NACK */
                    Com_B_send_NACK(Com_B_pack.Role_RX, Com_B_pack.Role_TX, Com_B_pack.CMD, RES_em.RES_Crc_Err, 0, Com_B_pack.CRC_calcu);
                    return RES_em.RES_Crc_Err;
                }
                else                                            // 校验 正确
                {
                    int Com_B_LEN = Com_B_pack.Len - 10;
                    byte[] Com_B_DATA = new byte[Com_B_LEN];
                    for (i = 0; i < Com_B_LEN; i++)
                    {
                        Com_B_DATA[i] = frame[i+8];
                    }

                    //if (Com_B_pack.Role_RX != Role_em.Role_PC_USB && Com_B_pack.Role_RX!=Role_broadcast)  // 不是我的，转发之
                    //{
                    //    Com_B_send_pack(Com_B_pack.Role_RX, Com_B_pack.Role_TX, Com_B_pack.CMD, Com_B_DATA, Com_B_LEN);
                    //}
                    //else if( Com_B_pack.Role_RX==My_Role || Com_B_pack.Role_RX==Role_broadcast )// 是我的，执行之
                    {
                        res = COM_B_Analyze_switch(Com_B_pack.Role_TX, Com_B_DATA, Com_B_LEN);

                        /* 回复 */
                        if (res == RES_em.RES_default)  // 不回复
                        { 
                            
                        }
                        else if (res == RES_em.RES_Ok)
                        {
                            Com_B_send_ACK(Com_B_pack.Role_RX, Com_B_pack.Role_TX, Com_B_pack.CMD, 0, Com_B_pack.CRC_calcu);
                        }
                        else
                        {
                            Com_B_send_NACK(Com_B_pack.Role_RX, Com_B_pack.Role_TX, Com_B_pack.CMD, res, 0, Com_B_pack.CRC_calcu);
                        }
                    }
                }
            }
            else
            {
                //printf("Com_B no begin\r\n");
                /* 回复失败 */
                //ACK_data[0] = RES_No_Begin;
                //Com_B_send_pack (Com_B_pack.Role_RX, Com_B_pack.Role_TX, CMD_NAK, (uint8_t *)ACK_data, 1);
                return RES_em.RES_No_Begin;
            }

            return RES_em.RES_Ok;
        }


        public static RES_em Com_B_Analyze_no_Role (byte[] rec_data, int len)
        {
            byte[] frame = new byte[10240];
            byte[] ACK_data = new byte[2];
            RES_em res = RES_em.RES_Ok;

            int begin;
            int i;

            //printf("Bt Rec a pack (at %s)\r\n", Time_print( GetTime_s() ));

            /* 寻找 开始标志 与 结束标志 */
            begin = Com_B_FindPackBegin(rec_data, len);
            if (begin > -1)  // 找到 开始标志 与 结束标志
            {
                for (i = 0; i < len - begin; i++)
                {
                    frame[i] = rec_data[i + begin];
                }

                /* 长度 */
                Com_B_pack.Len = (int)(frame[2] << 8 | frame[3]);

                /* 长度是否合法 */
                if (Com_B_pack.Len > 2000)
                {
                    /* 一帧解析完毕，销毁帧头 */
                    rec_data[begin + 0] = 0;
                    rec_data[begin + 1] = 0;
                    return RES_em.RES_default;
                }

                if (rec_data.Length <= Com_B_pack.Len + 7)
                {
                    //return RES_em.RES_short_length;
                }

                /* CMD */
                Com_B_pack.CMD = (CMD_em)(frame[4] << 8 | frame[5]);

                /* 校验 */
                Com_B_pack.CRC_RX = frame[Com_B_pack.Len - 2] << 8 | frame[Com_B_pack.Len - 1];
                Com_B_pack.CRC_calcu = CRC.CRC16_Modbus(frame, Com_B_pack.Len - 2);

                if (Com_B_pack.CRC_calcu != Com_B_pack.CRC_RX)  // 校验 不正确
                {
                    //printf("Com_B CRC Err, %d != %d\r\n", Com_B_pack.CRC_RX, Com_B_pack.CRC_calcu);
                    /* 发送NACK */
                    Com_B_send_NACK(Com_B_pack.Role_RX, Com_B_pack.Role_TX, Com_B_pack.CMD, RES_em.RES_Crc_Err, 0, Com_B_pack.CRC_calcu);
                    return RES_em.RES_Crc_Err;
                }
                else                                            // 校验 正确
                {
                    int Com_B_LEN = Com_B_pack.Len - 8;
                    byte[] Com_B_DATA = new byte[Com_B_LEN];
                    for (i = 0; i < Com_B_LEN; i++)
                    {
                        Com_B_DATA[i] = frame[i + 6];
                    }

                    //if (Com_B_pack.Role_RX != Role_em.Role_PC_USB && Com_B_pack.Role_RX!=Role_broadcast)  // 不是我的，转发之
                    //{
                    //    Com_B_send_pack(Com_B_pack.Role_RX, Com_B_pack.Role_TX, Com_B_pack.CMD, Com_B_DATA, Com_B_LEN);
                    //}
                    //else if( Com_B_pack.Role_RX==My_Role || Com_B_pack.Role_RX==Role_broadcast )// 是我的，执行之
                    {
                        res = COM_B_Analyze_switch(Com_B_pack.Role_TX, Com_B_DATA, Com_B_LEN);

                        /* 回复 */
                        if (res == RES_em.RES_default)  // 不回复
                        {

                        }
                        else if (res == RES_em.RES_Ok)
                        {
                            Com_B_send_ACK(Com_B_pack.Role_RX, Com_B_pack.Role_TX, Com_B_pack.CMD, 0, Com_B_pack.CRC_calcu);
                        }
                        else
                        {
                            Com_B_send_NACK(Com_B_pack.Role_RX, Com_B_pack.Role_TX, Com_B_pack.CMD, res, 0, Com_B_pack.CRC_calcu);
                        }
                    }
                }
            }
            else
            {
                //printf("Com_B no begin\r\n");
                /* 回复失败 */
                //ACK_data[0] = RES_No_Begin;
                //Com_B_send_pack (Com_B_pack.Role_RX, Com_B_pack.Role_TX, CMD_NAK, (uint8_t *)ACK_data, 1);
                return RES_em.RES_No_Begin;
            }

            return RES_em.RES_Ok;
        }

        public static RES_em COM_B_Analyze_switch(Role_em Role_TX, byte[] data, int len)
        {
            RES_em res = RES_em.RES_default;

            switch (Com_B_pack.CMD)
            {
                case CMD_em.CMD_NAK: res = CMD_Fun_NACK(Role_TX, data, len); break;
                case CMD_em.CMD_ACK: res = CMD_Fun_ACK(Role_TX, data, len); break;

                case CMD_em.CMD_AskDevInfo: res = CMD_Fun_AskDevInfo(Role_TX, data, len); break;
                case CMD_em.CMD_RspAskDevInfo: res = CMD_Fun_RspAskDevInfo(Role_TX, data, len); break;

                case CMD_em.CMD_AskSta: res = CMD_Fun_AskSta(Role_TX, data, len); break;
                case CMD_em.CMD_RspAskSta: res = CMD_Fun_RspAskSta(Role_TX, data, len); break;

                case CMD_em.CMD_Set: res = CMD_Fun_Set(Role_TX, data, len); break;
                case CMD_em.CMD_RT_set: res = CMD_Fun_RT_set(Role_TX, data, len); break;

                case CMD_em.CMD_Upgrade_Begin: res = CMD_Fun_Upgrade_Begin(Role_TX, data, len); break;
                case CMD_em.CMD_Upgrade_data: res = CMD_Fun_Upgrade_data(Role_TX, data, len); break;
                case CMD_em.CMD_Upgrade_End: res = CMD_Fun_Upgrade_End(Role_TX, data, len); break;

                case CMD_em.CMD_OTA_Begin: res = CMD_Fun_OTA_Begin(Role_TX, data, len); break;
                case CMD_em.CMD_OTA_data: res = CMD_Fun_OTA_data(Role_TX, data, len); break;
                case CMD_em.CMD_OTA_End: res = CMD_Fun_OTA_End(Role_TX, data, len); break;

                case CMD_em.CMD_text: res = CMD_Fun_text(Role_TX, data, len); break;

                case CMD_em.CMD_debug_text: res = CMD_Fun_debug_text(Role_TX, data, len); break;
                case CMD_em.CMD_debug_chart: res = CMD_Fun_debug_chart(Role_TX, data, len); break;

                default:            //printf("Unknow Pack 0x%02x\r\n", begin[2]);
                    break;
            }

            return res;
        }

        /***********************************************************************
         * NACK  ACK
         ***********************************************************************/
        public static RES_em CMD_Fun_NACK(Role_em Role_TX, byte[] data, int len)
        {
            Com_B_pack.NACK_count++;
            string log = "";

            /* 来自角色 */
            log += Role_TX.ToString().Replace("Role_", "");
            log += " ";

#if false
            /* cmd */
            if (data != null)
            {
                CMD_em cmd;
                cmd = (CMD_em)(data[0] << 8 | data[1]);
                log += cmd.ToString().Replace("CMD_", "");
            }
#endif

#if true
            /* res */
            RES_em res = new RES_em();
            res = (RES_em)(data[2]);
            log += res.ToString().Replace("RES_", "");
#endif

#if false
            /* 帧编号 */
            if (Com_B_pack.CMD == CMD_em.CMD_OTA_data ||
            Com_B_pack.CMD == CMD_em.CMD_Upgrade_data ||
            Com_B_pack.CMD == CMD_em.CMD_Voice_Upgrade_data ||
            Com_B_pack.CMD == CMD_em.CMD_Voice_OTA_data)
            {
                int num = data[3] << 8 | data[4];
                log += " NO." + num.ToString();
            }

            /* crc */
            if (res == RES_em.RES_Crc_Err)
            {
                int crc = data[5] << 8 | data[6];
                log += " CRC:" + crc.ToString();
            }
#endif
            log += " NACK\r\n";

            /* 显示 */
            Form_main.form_main.textBox_接收_add(log);

            return RES_em.RES_default;
        }

        public static RES_em CMD_Fun_ACK(Role_em Role_TX, byte[] data, int len)
        {
            Com_B_pack.ACK_count++;
            string log = "";

            /* 来自角色 */
            log += Role_TX.ToString().Replace("Role_", "");
            log += " ";
#if false
            /* cmd */
            if (data != null)
            { 
                CMD_em cmd;
                cmd = (CMD_em)(data[0] << 8 | data[1]);
                log += cmd.ToString().Replace("CMD_", "");
            }

            /* 帧编号 */
            if (Com_B_pack.CMD == CMD_em.CMD_OTA_data ||
            Com_B_pack.CMD == CMD_em.CMD_Upgrade_data ||
            Com_B_pack.CMD == CMD_em.CMD_Voice_Upgrade_data ||
            Com_B_pack.CMD == CMD_em.CMD_Voice_OTA_data)
            {
                int num = data[2] << 8 | data[3];
                log += " NO." + num.ToString();
            }
            log += " ";
#endif
            log += "ACK\r\n";

            /* 显示 */
            Form_main.form_main.textBox_接收_add(log);

            return RES_em.RES_default;
        }

        /***********************************************************************
         * AskDevInfo   RspAskDevInfo
         ***********************************************************************/
        public static RES_em CMD_Fun_AskDevInfo(Role_em Role_TX, byte[] data, int len)
        {

            return RES_em.RES_default;
        }

        static void Extract_FW_Version(string input)
        {
            // 按分号拆分出各个键值对
            string[] pairs = input.Split(';', StringSplitOptions.RemoveEmptyEntries);

            foreach (string pair in pairs)
            {
                // 查找以 "FW:" 开头的键值对 
                // 示例:"FW:12.34.56_A01;"
                // 12为主版本号，34为副版本号，56为修订版本号，A01为阶段标识
                if (pair.StartsWith("FW:"))
                {
                    // 提取冒号后的版本号部分
                    string versionStr = pair.Substring(3); // 跳过 "FW:"
                    // 先分割下划线，前面是版本号，后面是阶段标识
                    string[] versionParts = versionStr.Split('_');
                    string versionNum = versionParts[0]; // 12.34.56
                    string stage = versionParts.Length > 1 ? versionParts[1] : "";

                    // 分割点号
                    string[] nums = versionNum.Split('.');
                    int major = nums.Length > 0 ? int.Parse(nums[0]) : 0;
                    int minor = nums.Length > 1 ? int.Parse(nums[1]) : 0;
                    int patch = nums.Length > 2 ? int.Parse(nums[2]) : 0;

                    Robot_Master_Version_major = major;
                    Robot_Master_Version_minor = minor;
                    Robot_Master_Version_patch = patch;
                    // 可选：保存阶段标识
                    // string Robot_Master_Version_stage = stage;
                }
            }
        }

        public static RES_em CMD_Fun_RspAskDevInfo(Role_em Role_TX, byte[] data, int len)
        {
            int i;
            byte[] data_use = new byte[len];
            string HardInfo = "";

            for (i = 0; i < len; i++)
            {
                data_use[i] = data[i];
            }

            Com_B_pack.Seq_RspAskDevInfo++;

            switch (Role_TX)
            {
                case Role_em.Role_Robot:
                    HardInfo = System.Text.Encoding.Default.GetString(data_use);
                    Robot_Master_HardInfo = HardInfo;
                    Extract_FW_Version(HardInfo);
                    Form_main.form_main.textBox_接收_add("机器人信息: " + HardInfo + "\r\n");
                    break;

                case Role_em.Role_Screen:
                    HardInfo = System.Text.Encoding.Default.GetString(data_use);
                    Screen_HardInfo       = HardInfo;
                    Form_main.form_main.textBox_接收_add("Emoji屏信息: " + HardInfo + "\r\n");
                    break;

                case Role_em.Role_Remote_1:
                    BtRmt.RmtVersion0 = data_use[0];
                    BtRmt.RmtVersion1 = data_use[1];
                    BtRmt.RmtVersion_ok = 1;
                    HardInfo = BtRmt.RmtVersion0.ToString() + "." + BtRmt.RmtVersion1.ToString();
//                    Form_main.form_main.textBox_接收_add("遥控器信息: " + HardInfo + "\r\n");

                    break;

                case Role_em.Role_Remote_2: ; break;
                case Role_em.Role_Remote_3: ; break;
                case Role_em.Role_Phone_bt: ; break;
                case Role_em.Role_PC_USB: ; break;

                default:
                    HardInfo = System.Text.Encoding.Default.GetString(data_use);
                    Robot_Master_HardInfo = HardInfo;
                    Form_main.form_main.textBox_接收_add("未知型号: " + HardInfo + "\r\n"); 
                    break;
            }

            CMD_Fun_ACK(Com_B_pack.Role_TX, null, 0);

            return RES_em.RES_default;
        }


        /***********************************************************************
         * AskSta   RspAskSta
         ***********************************************************************/
        public static RES_em CMD_Fun_AskSta(Role_em Role_TX, byte[] data, int len)
        {

            return RES_em.RES_default;
        }

        public static RES_em CMD_Fun_RspAskSta(Role_em Role_TX, byte[] data, int len)
        {
            switch (Role_TX)
            {
                case Role_em.Role_Robot:        CMD_Fun_RspAskSta_Robot_Master(data, len); break;
                case Role_em.Role_Screen:       CMD_Fun_RspAskSta_Screen(data, len); break;
                case Role_em.Role_Remote_1:     break;
                case Role_em.Role_Remote_2:     break;
                case Role_em.Role_Remote_3:     break;
                case Role_em.Role_Phone_bt:     break;
                case Role_em.Role_PC_USB:       break;
                case Role_em.Role_PC_BLE:       break;

                default: break;
            }
            return RES_em.RES_default;
        }

        /* 主机RspAskSta_Robot_Master结构体 */
        public struct Com_B_RspAskSta_Robot_Master_t
        {
            // 电源状态
            public int charge_in;
            public int voltage_bat;// 1:电池电压
            public int voltage_USB;// 2：USB电压


            public UInt32 frame_count;
        };
        public static Com_B_RspAskSta_Robot_Master_t Sta_Robot_Master;

        public struct Com_B_RspAskSta_Robot_Pubbo_2_t
        {
            // 电源状态
            public bool charge_in;
            public bool charge_full;
            public int voltage_bat;// 1:电池电压
            public int voltage_USB;// 2：USB电压

            public UInt32 frame_seq;
        };
        public static Com_B_RspAskSta_Robot_Pubbo_2_t Sta_Robot_Pubbo_2;

        // 状态帧解析
        public static void CMD_Fun_RspAskSta_Robot_Master(byte[] data, long len)
        {
            switch (Robot_Master_Version_major)
            {
                case 1: Fun_RspAskSta_Robot_1(data, len); break;	// Pubbo 1代
                case 2: Fun_RspAskSta_Robot_2(data, len); break;	// Pubbo 2代
                default: break;
            }
        }

        public static void Fun_RspAskSta_Robot_1(byte[] data, long len)
        {
            byte temp;
            int sig;
            int abs;
            int index = 0;

            // 1.0:充电状态
            Sta_Robot_Master.charge_in = ((data[index] & BIT7) > 0) ? 1 : 0;
            // 1.1-7:电池电压 = 3.00 + 0.01*(byte&0x7f);	// 3.00~4.28
            Sta_Robot_Master.voltage_bat = 300 + (data[index] & 0x7f); index++; // 1
            // 2：USB电压 = 3.00 + 0.01*byte	// 3.00~5.55
            Sta_Robot_Master.voltage_USB = 300 + data[index]; index++;  // 2

            Sta_Robot_Master.frame_count++;//接收统计
        }

        // Pubbo 2代 状态帧解析
        public static void Fun_RspAskSta_Robot_2(byte[] data, long len)
        {
            byte temp;
            int sig, abs;//补码用
            int index = 0;
            Int32 temp_s32;
            Int16 temp_s16;

            // 0:pag

            // 1,2,3:充电状态, USB电压, 电池电压
            temp_s32 = (Int32)(data[index++] << 16 | data[index++] << 8 | data[index++]);

            Sta_Robot_Pubbo_2.charge_in   = ((temp_s32 & BIT23) > 0) ? true : false;
            Sta_Robot_Pubbo_2.charge_full = ((temp_s32 & BIT22) > 0) ? true : false;
            Sta_Robot_Pubbo_2.voltage_USB = (temp_s32 >> 11) & 0x7ff;
            Sta_Robot_Pubbo_2.voltage_bat = temp_s32 & 0x7ff;

            public int frame_count;
        };

        /***********************************************************************
         * text
         ***********************************************************************/
        public static RES_em CMD_Fun_text(Role_em Role_TX, byte[] data, int len)
        {
            string text = "";

            text = System.Text.Encoding.Default.GetString(data, 0, len);

            return RES_em.RES_Ok;
        }

        public static RES_em CMD_Fun_debug_text(Role_em Role_TX, byte[] data, int len)
        {
            int index = 0;
            Color color;
            string text = "";

            index = data[0] << 8 | data[1];
            color = Color.FromArgb(data[2], data[3], data[4]);
            text = System.Text.Encoding.Default.GetString(data, 5, len - 5);

            Form_debug_text.SetTextBoxProperties(index, color, text);

//            Form_main.Text_script_insert(index.ToString() + color.ToString() + text);

            return RES_em.RES_Ok;
        }

        public static RES_em CMD_Fun_debug_chart(Role_em Role_TX, byte[] data, int len)
        {
#if false
            double num1 = 0, num2 = 0, num3 = 0, num4 = 0;

            num1 = data[0] << 8 | data[1];
            num2 = data[2] << 8 | data[3];
            num3 = data[4] << 8 | data[5];
            num4 = data[6] << 8 | data[7];
#endif
            //chart_line_add_point(num1, num2, num3, num4);
            int index = data [0];
            int num = (Int16)(data[1] << 8 | data[2]);
            Form_debug_chart.Form_debug_chart_add_point(index, num);

            return RES_em.RES_Ok;
        }

        /********************************* Upgrade ****************************************/
        public static RES_em CMD_Fun_Upgrade_Begin(Role_em Role_TX, byte[] data, int len)
        {

            return RES_em.RES_Ok;
        }

        public static RES_em CMD_Fun_Upgrade_data(Role_em Role_TX, byte[] data, int len)
        {

            return RES_em.RES_Ok;
        }

        public static RES_em CMD_Fun_Upgrade_End(Role_em Role_TX, byte[] data, int len)
        {

            return RES_em.RES_Ok;
        }

        /********************************* OTA ****************************************/
        public static RES_em CMD_Fun_OTA_Begin(Role_em Role_TX, byte[] data, int len)
        {

            return RES_em.RES_Ok;
        }

        public static RES_em CMD_Fun_OTA_data(Role_em Role_TX, byte[] data, int len)
        {

            return RES_em.RES_Ok;
        }

        public static RES_em CMD_Fun_OTA_End(Role_em Role_TX, byte[] data, int len)
        {

            return RES_em.RES_Ok;
        }

    }
}

