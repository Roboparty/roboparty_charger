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
using static 移动机器人上位机.OID_jigsaw;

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

            CMD_BT_STA          = 0x00BE,   // 蓝牙状态帧

            CMD_AskDevInfo      = 0x0000,   // 询问设备信息
            CMD_RspAskDevInfo   = 0x8000,   // 回复设备信息帧

            CMD_AskSta          = 0x0001,   // 询问状态帧
            CMD_RspAskSta       = 0x8001,   // 回复状态帧

            CMD_Set             = 0x0002,   // 设置及操作指令
            CMD_RT_set          = 0x0003,   // 实时操作指令
            CMD_Prog_bt         = 0x0004,   // 蓝牙设备发出读取串指令

            CMD_ASR_RES         = 0x0005,   // 语音识别结果

            /* GUI */
            CMD_GUI             = 0x00E0,   // GUI

            /* OTA */
            CMD_OTA_Begin       = 0x00A0,   // 蓝牙设备发出的OTA 开始
            CMD_OTA_data        = 0x00A1,   // 蓝牙设备发出的OTA ing
            CMD_OTA_End         = 0x00A2,   // 蓝牙设备发出的OTA 结束

            CMD_Upgrade_Begin   = 0x00B0,   // 机器人主机升级 开始
            CMD_Upgrade_data    = 0x00B1,   // 机器人主机升级 ing
            CMD_Upgrade_End     = 0x00B2,   // 机器人主机升级 结束

            /* Voice_Upgrade */
            CMD_Voice_Upgrade_Begin = 0x00C0,   // 语音芯片Upgrade 开始，1024
            CMD_Voice_Upgrade_data  = 0x00C1,    // 语音芯片Upgrade ing
            CMD_Voice_Upgrade_End   = 0x00C2, // 语音芯片Upgrade 结束

            /* Voice_OTA */
            CMD_Voice_OTA_Begin = 0x00CA,   // 语音芯片OTA 开始，128
            CMD_Voice_OTA_data  = 0x00CB,    // 语音芯片OTA ing
            CMD_Voice_OTA_End   = 0x00CC,   // 语音芯片OTA 结束

            CMD_BT_Prog         = 0xBE00,   // 蓝牙遥控编程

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

            Role_Screen         = 0x02, // 普通屏幕
            Role_Screen_AI      = 0x03,  // AI屏幕

            Role_Remote_1       = 0x04,   // 遥控器
            Role_Remote_2       = 0x05,   // 遥控器
            Role_Remote_3       = 0x06,   // 遥控器

            Role_Phone_bt       = 0x07,  // 手机APP
            Role_Phone_WiFi     = 0x08, // 手机APP_wifi
            Role_PC_USB         = 0x09, // 电脑
            Role_PC_BLE         = 0x0A, // 电脑蓝牙
            Role_PC_Server      = 0x0B, // 云端服务器

            Role_Brain_Wave     = 0x0C, // 脑电波遥控模块
            Role_OID_Pen        = 0x0D,	// 点读笔

            /* 电机 */
            Role_Motor_Arm      = 0x50, //扩展电机，手臂
            Role_Motor_Smart    = 0x51,	//扩展电机，智能电机

            Role_IC_BLE         = 0xBE,	// 蓝牙模块

            Role_broadcast      = 0x0F, // 广播
        }

        /* 语音识别结果枚举 */
        public enum ASR_res_em
        {
            ASR_res_欢迎语 = 1,    //	welcome	欢迎语
            ASR_res_休息语 = 2,        //	sleep	休息语
            ASR_res_你好小鲸		= 3,  	//	Wake_up	你好小晶(待定)
            ASR_res_增大音量		= 4, 	//	Voice_up	增大音量
            ASR_res_减小音量		= 5,	//	Voice_down	减小音量
            ASR_res_最大音量		= 6,	//	Voice_max	最大音量
            ASR_res_安静		= 7, 	//	Be_quiet	安静
						
            ASR_res_编程开始		= 8,  	//	Prog_begins	编程开始
            ASR_res_开始运行		= 9, 	//	Prog_run	开始运行
            ASR_res_停止运行		= 10,	//	Prog_stop	停止运行
            ASR_res_跳舞		= 11,	//	Have_a_dance	跳舞
            ASR_res_撒娇		= 12, 	//	Be_cute	撒娇
            ASR_res_打招呼		= 13,	//	Say_hello	打招呼
						
            ASR_res_前进		= 14,  	//	go_forward	前进
            ASR_res_持续前进		= 15, 	//	keep_go_forward	持续前进
            ASR_res_后退		= 16, 	//	go_backward	后退
            ASR_res_持续后退		= 17, 	//	keep_go_backward	持续后退
            ASR_res_左转		= 18,	//	Turn_left	左转
            ASR_res_持续向左		= 19, 	//	keep_Turn_left	持续向左
            ASR_res_右转		= 20,  	//	Turn_right	右转
            ASR_res_持续向右		= 21, 	//	keep_Turn_right	持续向右
            ASR_res_掉头		= 22, 	//	Turn_around	掉头
            ASR_res_抬头		= 23, 	//	Head_up	抬头
            ASR_res_低头		= 24,	//	Head_down	低头
            ASR_res_点头		= 25, 	//	Head_nod	点头
            ASR_res_加速		= 26,	//	Speed_up	加速
            ASR_res_减速		= 27,  	//	Speed_down	减速
            ASR_res_开始巡线		= 28,	//	start_patrol	开始巡线
            ASR_res_停止巡线		= 29,  	//	end_patrol	停止巡线
            ASR_res_巡线到路口		= 30, 	//	patrol_to_road	巡线到路口
            ASR_res_路口右转		= 31,	//	Crossroad_turn_right	路口右转
            ASR_res_路口左转		= 32, 	//	Crossroad_turn_left	路口左转
						
            ASR_res_弹钢琴		= 33,  	//	Play_piano	弹钢琴
            ASR_res_唱首歌		= 34, 	//	sing_song	唱首歌
            ASR_res_有触摸		= 35,	//	be_touch	有触摸
            ASR_res_点赞		= 36, 	//	give_like	点赞
						
            ASR_res_学鸭子叫		= 37,	//	Be_a_duck	学鸭子叫
            ASR_res_学鸟叫		= 38,	//	Be_a_bird	学鸟叫
            ASR_res_马蹄声		= 39,  	//	Be_a_horse	马蹄声
            ASR_res_学羊叫		= 40,  	//	Be_a_sheep	学羊叫
            ASR_res_学猫叫		= 41,	//	Be_a_cat	学猫叫
            ASR_res_学狗叫		= 42,	//	Be_a_dog	学狗叫
            ASR_res_学牛叫		= 43,	//	Be_a_cow	学牛叫
            ASR_res_学恐龙叫		= 44,	//	Be_a_dinosaur	学恐龙叫
            ASR_res_学鸡叫		= 45,	//	Be_a_rooster	学鸡叫
            ASR_res_飞机起飞		= 46,  	//	Be_a_plane	飞机起飞
            ASR_res_直升机起飞		= 47, 	//	Be_a_helicopter	直升机起飞
            ASR_res_汽车启动		= 48,	//	Be_a_car	汽车启动
            ASR_res_坦克开炮		= 49,	//	Be_a_tank	坦克开炮
						
            ASR_res_显示红色		= 50,	//	Red_Light	显示红色
            ASR_res_显示绿色		= 51, 	//	Green_Light	显示绿色
            ASR_res_显示蓝色		= 52,  	//	Blue_Light	显示蓝色
            ASR_res_显示黄色		= 53,	//	Yellow_Light	显示黄色
            ASR_res_显示紫色		= 54,	//	Purple_Light	显示紫色
            ASR_res_显示青色		= 55,  	//	Cyan_Light	显示青色
            ASR_res_灯光开		= 56,	//	Light_on	灯光开
            ASR_res_灯光关		= 57,	//	Light_off	灯光关
						
            ASR_res_随机数		= 58,  	//	Random_num	随机数
            ASR_res_循环开始		= 59,	//	Start_repeat	循环开始
            ASR_res_循环结束		= 60,  	//	End_repeat	循环结束
            ASR_res_循环直到		= 61,	//	Repeat_until	循环直到
            ASR_res_等待直到		= 62,  	//	Wait_until	等待直到
            ASR_res_有障碍		= 63,	//	Obstacle_detected	有障碍
            ASR_res_无障碍		= 64,	//	No_obstacle_detected	无障碍
            ASR_res_等待1s		= 65, 	//	Wait_1s	等待1s
						
            ASR_res_删除		= 66,  	//	delete	删除
            ASR_res_清空程序		= 67,	//	clran	清空程序
            ASR_res_返回		= 68,	//	back	返回
						
            ASR_res_遥控模式		= 69, 	//	mode_remote	遥控模式
            ASR_res_颜色识别		= 70, 	//	mode_color_dist	颜色识别
            ASR_res_活泼模式		= 71, 	//	mode_lively	活泼模式
            ASR_res_显示表情		= 72,  	//	mode_emoji	显示表情
						
            ASR_res_赛车		= 73,	//	game_CarRace	赛车
            ASR_res_贪吃蛇		= 74,	//	snake_eat	贪吃蛇
            ASR_res_水果机		= 75,  	//	Game_Fruit	水果机
            ASR_res_睡觉		= 76,  	//	mode_sleep	睡觉
            ASR_res_显示菜单		= 77,	//	menu	显示菜单
            ASR_res_蓝牙配对		= 78, 	//	bt_bind	蓝牙配对
						
						
            ASR_res_心跳声		= 79,	//	heart	心跳声
            ASR_res_哈哈		= 80,	//	haha	哈哈
            ASR_res_哇哦		= 81, 	//	wow	哇哦
            ASR_res_吹口哨		= 82, 	//	whistle	吹口哨
						
            ASR_res_说你好		= 83,	//	say_hello	说你好
            ASR_res_说欢迎		= 84, 	//	say_welcome	说欢迎
            ASR_res_说请多关照		= 85,	//	say_care	说请多关照
            ASR_res_说谢谢		= 86,  	//	say_thanks	说谢谢
            ASR_res_说再见		= 87, 	//	say_bye	说再见
            ASR_res_汽车鸣笛		= 88,	//	car_didi	汽车鸣笛
            ASR_res_警车声		= 89, 	//	car_110	警车声
            ASR_res_消防车		= 90, 	//	car_120	消防车
            ASR_res_救护车		= 91, 	//	car_119	救护车
						
            ASR_res_无限重复开始		= 92,	//	repeat_while	无限重复开始
            ASR_res_无限重复结束		= 93,	//	repeat_while_end	无限重复结束
            ASR_res_多次重复开始		= 94,  	//	repeat_for	多次重复开始
            ASR_res_重复结束		= 95,  	//	repeat_for_end	重复结束
            ASR_res_循环直到有障碍		= 96,	//	repeat_while_obs	循环直到有障碍
            ASR_res_循环直到无障碍		= 97, 	//	repeat_while_no_obs	循环直到无障碍
            ASR_res_等待直到有障碍		= 98,	//	wait_obs	等待直到有障碍
            ASR_res_等待直到无障碍		= 99, 	//	wait_no_obs	等待直到无障碍
						
            ASR_res_数字一		= 100,  	//	num_1	数字一
            ASR_res_数字二		= 101,  	//	num_2	数字二
            ASR_res_数字三		= 102,  	//	num_3	数字三
            ASR_res_数字四		= 103,  	//	num_4	数字四
            ASR_res_数字五		= 104,  	//	num_5	数字五
            ASR_res_数字六		= 105,  	//	num_6	数字六
            ASR_res_数字七		= 106,  	//	num_7	数字七
            ASR_res_数字八		= 107,  	//	num_8	数字八
            ASR_res_数字九		= 108,  	//	num_9	数字九
            ASR_res_数字十		= 109,	//	num_10	数字十

        };


        /* 图像识别结果枚举 */
        public enum IMR_res_em
        {
            IMR_None = 0,   //	无
            IMR_Apple = 1,  //	苹果
            IMR_Banana = 2, //	香蕉
            IMR_Persimmon = 3,  //	柿子
            IMR_Pear = 4,   //	梨


            IMR_Duck = 20,  //	鸭子
            IMR_Horse = 21, //	马
            IMR_Sheep = 22, //	羊
            IMR_Cat = 23,   //	猫
            IMR_Dog = 24,   //	狗
            IMR_Cattle = 25,    //	牛
            IMR_Chicken = 26,   //	鸡


            IMR_Car = 40,   //	汽车
            IMR_Plane = 41, //	飞机
            IMR_Tank = 42,  //	坦克


            IMR_Error = 255,	//	错误
        };


        /*************************************
        * 表情枚举
        **************************************/
        public enum emoji_id
        {
            emoji_None = 0, //	None
            emoji_quite_blink = 1,  //	大眼睛
            emoji_blink = 2,    //	眨眼睛00
            emoji_happy = 3,    //	开心
            emoji_cry = 4,  //	伤心
            emoji_disgust = 5,  //	讨厌
            emoji_bin_dizzy = 6,    //	眩晕
            emoji_vomiting = 7, //	呕吐
            emoji_bin_amazing = 8,  //	惊讶
            emoji_bored = 9,    //	无聊
            emoji_cowboy = 10,  //	牛仔
            emoji_think = 11,   //	思考
            emoji_good_job = 12,    //	点赞
            emoji_livel_up = 13,    //	活泼-上
            emoji_livel_dw = 14,    //	活泼-下
            emoji_livel_lf = 15,    //	活泼-左转圈
            emoji_livel_rt = 16,    //	活泼-右转圈
            emoji_look_left = 17,   //	活泼-左
            emoji_look_right = 18,  //	活泼-右
            emoji_pick_up = 19, //	拾取
            emoji_defense = 20, //	防护
            emoji_attack = 21,  //	攻击
            emoji_alarm_clock = 22, //	闹钟
            emoji_dance = 23,   //	舞蹈
            emoji_sleep = 24,   //	睡觉

            // ...
            emoji_smile = 25,   //	微笑
            emoji_heartbeat = 26,   //	舒服/心动
            emoji_wink = 27,    //	调皮
            emoji_sad = 28, //	忧伤
            emoji_heart_broken = 29,    //	悲伤
            emoji_anger = 30,   //	愤怒
            emoji_amazing = 31, //	惊讶2
            emoji_fear = 32,    //	害怕
            emoji_question = 33,    //	疑问
            emoji_look = 34,    //	看看
            emoji_indifferent = 35, //	冷酷
            emoji_music = 36,   //	音乐
            emoji_ghost = 37,   //	幽灵
            emoji_bullet = 38,  //	射击
            emoji_money = 39,   //	贪财

            emoji_eat = 40, //	吃
            emoji_funny = 41,   //	古灵精怪
            emoji_holiday = 42, //	度假
            emoji_interest = 43,    //	兴趣
            emoji_inspiration = 44, //	灵感
            emoji_expectation = 45, //	期待
            emoji_talk = 46,    //	说话
            emoji_whales = 47,  //	鲸鱼

            emoji_test = 48,	//	测试
        };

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

                case CMD_em.CMD_BT_STA: res = CMD_Fun_BT_STA(Role_TX, data, len); break;

                case CMD_em.CMD_AskDevInfo: res = CMD_Fun_AskDevInfo(Role_TX, data, len); break;
                case CMD_em.CMD_RspAskDevInfo: res = CMD_Fun_RspAskDevInfo(Role_TX, data, len); break;

                case CMD_em.CMD_AskSta: res = CMD_Fun_AskSta(Role_TX, data, len); break;
                case CMD_em.CMD_RspAskSta: res = CMD_Fun_RspAskSta(Role_TX, data, len); break;

                case CMD_em.CMD_Set: res = CMD_Fun_Set(Role_TX, data, len); break;
                case CMD_em.CMD_RT_set: res = CMD_Fun_RT_set(Role_TX, data, len); break;
                case CMD_em.CMD_Prog_bt: res = CMD_Fun_Prog_bt(Role_TX, data, len); break;

                case CMD_em.CMD_Upgrade_Begin: res = CMD_Fun_Upgrade_Begin(Role_TX, data, len); break;
                case CMD_em.CMD_Upgrade_data: res = CMD_Fun_Upgrade_data(Role_TX, data, len); break;
                case CMD_em.CMD_Upgrade_End: res = CMD_Fun_Upgrade_End(Role_TX, data, len); break;

                case CMD_em.CMD_OTA_Begin: res = CMD_Fun_OTA_Begin(Role_TX, data, len); break;
                case CMD_em.CMD_OTA_data: res = CMD_Fun_OTA_data(Role_TX, data, len); break;
                case CMD_em.CMD_OTA_End: res = CMD_Fun_OTA_End(Role_TX, data, len); break;

                case CMD_em.CMD_BT_Prog: break;// 蓝牙遥控编程

                case CMD_em.CMD_Voice_Upgrade_Begin: break;// 语音芯片OTA 开始，1024
                case CMD_em.CMD_Voice_Upgrade_data: break;// 语音芯片OTA ing
                case CMD_em.CMD_Voice_Upgrade_End: break;// 语音芯片OTA 结束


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

                case Role_em.Role_Screen_AI:
                    HardInfo = System.Text.Encoding.Default.GetString(data_use);
                    Screen_AI_HardInfo    = HardInfo;
                    Form_main.form_main.textBox_接收_add("AI屏信息: " + HardInfo + "\r\n");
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
                case Role_em.Role_Screen_AI:    CMD_Fun_RspAskSta_Screen_AI(data, len); break;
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


        /* 心跳包携带的状态机 */
        public enum Com_B_Pag_em
        {
            综合模式 = 0x00,	//	综合模式（开机默认）
            语音控制 = 0x01,	//	语音控制
            活泼模式 = 0x02,   //	活泼模式

            低功耗 = 0x0E,	//	低功耗
            睡眠 = 0x0F,	//	睡眠

            遥控编程 = 0x11,	//	遥控编程模式
            遥控运行 = 0x12,	//	遥控编程运行

            脚本下载        = 0x20,	//	电脑编程模式(下载)
            脚本运行 = 0x21,	//	电脑编程运行
            运行结束 = 0x22,	//	电脑编程运行结束

            动作组合 = 0x25,	//	执行动作组合

            语音编程 = 0x30,	//	屏幕语音编程
            语音运行 = 0x31,	//	屏幕编程运行

            剧情模式 = 0x40,	//	剧情模式
            开机引导 = 0x4F,	//	第一次开机引导

            内容操作 = 0x50,	//	内容操作，此时屏幕为主机

            自由表情 = 0x60,	//	自由表情

            巡线 = 0x70,	//	巡线
            颜色识别 = 0x71,   //	颜色识别

            贪吃蛇 = 0x80, //	贪吃蛇
            飞翔的小鸟 = 0x81, //	飞翔的小鸟
            赛车 = 0x82, //	赛车
            Game_FruitNinja = 0x83, //	水果忍者
            Game_Tetris     = 0x84, //	俄罗斯方块
            Game_Piano      = 0x85, //	钢琴
            Game_Fruit      = 0x86, //	水果机
            Game_Music      = 0x87, //	音乐
            Game_2048       = 0x88, //	2048

            AI            = 0xA0,	//	AI屏...

            蓝牙已断开 = 0xB0,	//	蓝牙已断开
            蓝牙已连接 = 0xB1,	//	蓝牙已连接
            蓝牙设置 = 0xB2,	//	蓝牙设置

            BT_OTA        = 0xBF,	//	蓝牙自身的OTA

            开机 = 0xF0,	//	开机
            关机 = 0xF1,	//	关机
            充电 = 0xF2,	//	充电
            充满 = 0xF3,	//	充满
            低电量提醒 = 0xF4,	//	低电量提醒

            debug         = 0xFD,	//	debug
            工程模式 = 0xFE,	//	工程模式
            系统升级 = 0xFF,	//	系统升级
        };


        /* 颜色识别结果枚举 */
        public enum Color_dist_res_em
        {
            cs_Red = 0, //	红
            cs_Orange = 1,  //	橙
            cs_Yellow = 2,  //	黄
            cs_Green = 3,   //	绿
            cs_Cyan = 4,    //	青
            cs_Blue = 5,    //	蓝
            cs_Purple = 6,  //	紫
            cs_White = 7,   //	白
            cs_Black = 8,   //	黑

            cs_None = 255,
        };

        /* 主机RspAskSta_Robot_Master结构体 */
        public struct Com_B_RspAskSta_Robot_Master_t
        {
            // pag
            public Com_B_Pag_em mode;

            // 电源状态
            public int charge_in;
            public int voltage_bat;// 1:电池电压
            public int voltage_USB;// 2：USB电压

            // 电机功率
            public int Motor_val_0;
            public int Motor_val_1;

            // 电机转速
            public int Encoder_speed_0;
            public int Encoder_speed_1;

            // 电机转速
            public int Encoder_0;
            public int Encoder_1;

            // 陀螺仪信息
            public Int16 Gyro_0;
            public Int16 Gyro_1;
            public Int16 Gyro_2;

            // 加速度信息
            public Int16 Acc_0;
            public Int16 Acc_1;
            public Int16 Acc_2;

            // 角度信息
            public Int16 imu_0;
            public Int16 imu_1;
            public Int16 imu_2;

            // 2个触摸按键状态、蓝牙状态，下方3个按键状态、红外传感器状态
            public int key_ON_sta;
            public int key_1_sta;
            public int key_2_sta;
            public int Bt_sta;
            public int TP1_sta;
            public int TP2_sta;
            public int MIC_sta;
            public int IRdis_sta;

            // 遥控按键
            public int remote_key_0;
            public int remote_key_1;
            public int remote_key_2;

            // 光照状态
            public int adc_Lumin;

            // 灰度传感器
            public int Gray_in_0;
            public int Gray_in_1;
            public int Gray_in_2;
            public int Gray_in_3;
            public int Gray_in_4;

            // 颜色
            public int RGB_in_0;
            public int RGB_in_1;
            public int RGB_in_2;

            // 识别到的颜色
            public Color_dist_res_em color_res;

            // emoji_id
            public emoji_id emoji_id;

            // 进度条
            public int Pag_arg;

            // 一些配置参数
            public int BLE_Enable;
            public int ASR_Enable;
            public int Teach_Enable;
            public int voice_vol;
            public int Rmt_sped;    // 遥控速度

            // 扩展件连接状态
            public int LCD_emoji_online;
            public int LCD_AI_online;

            public int IIC_Power;    // IIC供电

            public UInt32 frame_count;
        };
        public static Com_B_RspAskSta_Robot_Master_t Sta_Robot_Master;

        public struct Com_B_RspAskSta_Robot_Pubbo_2_t
        {
            // pag
            public Com_B_Pag_em mode;

            // 电源状态
            public bool charge_in;
            public bool charge_full;
            public int voltage_bat;// 1:电池电压
            public int voltage_USB;// 2：USB电压

            // 电机功率
            public int Motor_val_0;
            public int Motor_val_1;

            // 电机转速
            public int Encoder_speed_0;
            public int Encoder_speed_1;

            // 电机转速
            public int Encoder_0;
            public int Encoder_1;

            // 陀螺仪信息
            public Int16 Gyro_0;
            public Int16 Gyro_1;
            public Int16 Gyro_2;

            // 加速度信息
            public Int16 Acc_0;
            public Int16 Acc_1;
            public Int16 Acc_2;

            // 角度信息
            public Int16 imu_0;
            public Int16 imu_1;
            public Int16 imu_2;

            // 2个触摸按键状态、蓝牙状态，下方3个按键状态、红外传感器状态
            public int key_ON_sta;
            public int key_1_sta;
            public int key_2_sta;
            public int Bt_sta;
            public int TP1_sta;
            public int TP2_sta;
           
            // 麦克风
            public int MIC_1;
            public int MIC_2;

            // 红外传感器
            public int IRdis_1;
            public int IRdis_2;

            // 光照亮度
            public int Lumin_1;
            public int Lumin_2;

            // 点读笔
            public bool On_SIG;                             // 有信号
            public OID_code_em OID_code; 					// 点读笔事件
            public int OID_seq;

            public int OID_Pos_X, OID_Pos_Y, OID_Pos_count;
            public int OID_Angle, OID_Angle_count;

            public OID_Jigsaw_Enum OID_jigsaw;

            public bool OID_Fault;    // 传感器故障状态

            /* 小车位置 */
            public int Car_Pos_X;
            public int Car_Pos_Y;

            // emoji_id
            public emoji_id emoji_id;

            // 进度条
            public int Pag_arg;

            // 一些配置参数
            public int BLE_Enable;
            public int ASR_Enable;
            public int Teach_Enable;
            public int voice_vol;
            public int Rmt_sped;    // 遥控速度

            // 扩展件连接状态
            public int LCD_emoji_online;
            public int LCD_AI_online;

            public int IIC_Power;    // IIC供电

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

            // 0:pag
            Sta_Robot_Master.mode = (Com_B_Pag_em)(data[index] & 0x3f); index++;   // 0

            // 1.0:充电状态
            Sta_Robot_Master.charge_in = ((data[index] & BIT7) > 0) ? 1 : 0;
            // 1.1-7:电池电压 = 3.00 + 0.01*(byte&0x7f);	// 3.00~4.28
            Sta_Robot_Master.voltage_bat = 300 + (data[index] & 0x7f); index++; // 1
            // 2：USB电压 = 3.00 + 0.01*byte	// 3.00~5.55
            Sta_Robot_Master.voltage_USB = 300 + data[index]; index++;  // 2

            // 3，4右电机功率（补码）
            temp = data[index];
            abs = (temp & 0x7f);
            if ((temp & BIT7) == 0) { sig = 1; }
            else { sig = -1; abs ^= 0x7f; abs += 1; }
            Sta_Robot_Master.Motor_val_0 = sig * abs; index++;// 3

            temp = data[index];
            abs = (temp & 0x7f);
            if ((temp & BIT7) == 0) { sig = 1; }
            else { sig = -1; abs ^= 0x7f; abs += 1; }
            Sta_Robot_Master.Motor_val_1 = sig * abs; index++;// 4

            // 5,6左电机转速
            Sta_Robot_Master.Encoder_speed_0 = data[index]; index++;   // 5
            Sta_Robot_Master.Encoder_speed_1 = data[index]; index++;   // 6

            // 7,8, 9,10编码器
            Sta_Robot_Master.Encoder_0 = (UInt16)(data[index] << 8 | data[index + 1]); index += 2;   // 7,8
            Sta_Robot_Master.Encoder_1 = (UInt16)(data[index] << 8 | data[index + 1]); index += 2;   // 9,10

            // 陀螺仪信息
            Sta_Robot_Master.Gyro_0 = (Int16)(data[index] << 8 | data[index + 1]); index += 2;
            Sta_Robot_Master.Gyro_1 = (Int16)(data[index] << 8 | data[index + 1]); index += 2;
            Sta_Robot_Master.Gyro_2 = (Int16)(data[index] << 8 | data[index + 1]); index += 2;

            // 加速度信息
            Sta_Robot_Master.Acc_0 = (Int16)(data[index] << 8 | data[index + 1]); index += 2;
            Sta_Robot_Master.Acc_1 = (Int16)(data[index] << 8 | data[index + 1]); index += 2;
            Sta_Robot_Master.Acc_2 = (Int16)(data[index] << 8 | data[index + 1]); index += 2;

            // 角度信息
            Sta_Robot_Master.imu_0 = (Int16)(data[index] << 8 | data[index + 1]); index += 2;
            Sta_Robot_Master.imu_1 = (Int16)(data[index] << 8 | data[index + 1]); index += 2;
            Sta_Robot_Master.imu_2 = (Int16)(data[index] << 8 | data[index + 1]); index += 2;

            // 25: 2个触摸按键状态、蓝牙状态，下方3个按键状态、红外传感器状态
            Sta_Robot_Master.key_ON_sta = ((data[index] & BIT0) > 0) ? 1 : 0;
            Sta_Robot_Master.key_1_sta = ((data[index] & BIT1) > 0) ? 1 : 0;
            Sta_Robot_Master.key_2_sta = ((data[index] & BIT2) > 0) ? 1 : 0;

            Sta_Robot_Master.Bt_sta = ((data[index] & BIT3) > 0) ? 1 : 0;

            Sta_Robot_Master.TP1_sta = ((data[index] & BIT4) > 0) ? 1 : 0;
            Sta_Robot_Master.TP2_sta = ((data[index] & BIT5) > 0) ? 1 : 0;
            Sta_Robot_Master.MIC_sta = ((data[index] & BIT6) > 0) ? 1 : 0;
            Sta_Robot_Master.IRdis_sta = ((data[index] & BIT7) > 0) ? 1 : 0; index++; // 

            Sta_Robot_Master.remote_key_0 = data[index]; index++;  // 
            Sta_Robot_Master.remote_key_1 = data[index]; index++;  // 
            Sta_Robot_Master.remote_key_2 = data[index]; index++;  // 

            // 遥控按键
            //Bt_Analyze_Package(Sta_Robot_Master.remote_key);

            // 29 光照状态
            Sta_Robot_Master.adc_Lumin = data[index]; index++;  // 

            // 30,31,32,33,34 灰度传感器
            Sta_Robot_Master.Gray_in_0 = data[index]; index++; // 
            Sta_Robot_Master.Gray_in_1 = data[index]; index++; // 
            Sta_Robot_Master.Gray_in_2 = data[index]; index++; // 
            Sta_Robot_Master.Gray_in_3 = data[index]; index++; // 
            Sta_Robot_Master.Gray_in_4 = data[index]; index++; // 

            // 35,36,37 颜色
            Sta_Robot_Master.RGB_in_0 = data[index]; index++;  // 
            Sta_Robot_Master.RGB_in_1 = data[index]; index++;  // 
            Sta_Robot_Master.RGB_in_2 = data[index]; index++;  // 

            // 识别到的颜色
            Sta_Robot_Master.color_res = (Color_dist_res_em)data[index]; index++;  // 

            // emoji_id
            Sta_Robot_Master.emoji_id = (emoji_id)data[index]; index++;  // 

            // 进度条
            Sta_Robot_Master.Pag_arg = data[index]; index++;  // 

            // 一些配置参数
            temp = data[index]; index++;    // 
            Sta_Robot_Master.BLE_Enable = ((temp & BIT0) > 0) ? 1 : 0;//蓝牙通信开关
            Sta_Robot_Master.ASR_Enable = ((temp & BIT1) > 0) ? 1 : 0;//语音识别开关
            Sta_Robot_Master.Teach_Enable = ((temp & BIT2) > 0) ? 1 : 0;//教学开关
            Sta_Robot_Master.Rmt_sped = (temp >> 6) & 0x03;      // 遥控速度

            // 一些配置参数
            temp = data[index]; index++;    // 
            Sta_Robot_Master.voice_vol = temp & 0x03;//音量

            // 扩展件连接状态
            temp = data[index]; index++;    // 
            Sta_Robot_Master.LCD_emoji_online = ((temp & BIT0) > 0) ? 1 : 0;    // 萌趣屏在线
            Sta_Robot_Master.LCD_AI_online = ((temp & BIT1) > 0) ? 1 : 0;    // 智趣屏在线

            Sta_Robot_Master.IIC_Power = ((temp & BIT4) > 0) ? 1 : 0;    // IIC供电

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
            Sta_Robot_Pubbo_2.mode = (Com_B_Pag_em)(data[index]); index++;   // 0

            // 1,2,3:充电状态, USB电压, 电池电压
            temp_s32 = (Int32)(data[index++] << 16 | data[index++] << 8 | data[index++]);

            Sta_Robot_Pubbo_2.charge_in   = ((temp_s32 & BIT23) > 0) ? true : false;
            Sta_Robot_Pubbo_2.charge_full = ((temp_s32 & BIT22) > 0) ? true : false;
            Sta_Robot_Pubbo_2.voltage_USB = (temp_s32 >> 11) & 0x7ff;
            Sta_Robot_Pubbo_2.voltage_bat = temp_s32 & 0x7ff;

            // 4，5右电机功率（补码）
            temp = data[index];
            abs = (temp & 0x7f);
            if ((temp & BIT7) == 0) { sig = 1; }
            else { sig = -1; abs ^= 0x7f; abs += 1; }
            Sta_Robot_Pubbo_2.Motor_val_0 = sig * abs; index++;// 3

            temp = data[index];
            abs = (temp & 0x7f);
            if ((temp & BIT7) == 0) { sig = 1; }
            else { sig = -1; abs ^= 0x7f; abs += 1; }
            Sta_Robot_Pubbo_2.Motor_val_1 = sig * abs; index++;// 4

            // 6,7左电机转速
            Sta_Robot_Pubbo_2.Encoder_speed_0 = data[index]; index++;   // 5
            Sta_Robot_Pubbo_2.Encoder_speed_1 = data[index]; index++;   // 6

            // 8,9, 10,11编码器
            Sta_Robot_Pubbo_2.Encoder_0 = (UInt16)(data[index] << 8 | data[index + 1]); index += 2;   // 7,8
            Sta_Robot_Pubbo_2.Encoder_1 = (UInt16)(data[index] << 8 | data[index + 1]); index += 2;   // 9,10

            // 12,13, 14,15, 16,17 陀螺仪信息
            Sta_Robot_Pubbo_2.Gyro_0 = (Int16)(data[index] << 8 | data[index + 1]); index += 2;
            Sta_Robot_Pubbo_2.Gyro_1 = (Int16)(data[index] << 8 | data[index + 1]); index += 2;
            Sta_Robot_Pubbo_2.Gyro_2 = (Int16)(data[index] << 8 | data[index + 1]); index += 2;

            // 18,19, 20,21, 22,23 加速度信息
            Sta_Robot_Pubbo_2.Acc_0 = (Int16)(data[index] << 8 | data[index + 1]); index += 2;
            Sta_Robot_Pubbo_2.Acc_1 = (Int16)(data[index] << 8 | data[index + 1]); index += 2;
            Sta_Robot_Pubbo_2.Acc_2 = (Int16)(data[index] << 8 | data[index + 1]); index += 2;

            // 24,25, 26,27, 28,29 角度信息
            Sta_Robot_Pubbo_2.imu_0 = (Int16)(data[index] << 8 | data[index + 1]); index += 2;
            Sta_Robot_Pubbo_2.imu_1 = (Int16)(data[index] << 8 | data[index + 1]); index += 2;
            Sta_Robot_Pubbo_2.imu_2 = (Int16)(data[index] << 8 | data[index + 1]); index += 2;

            // 30: 2个触摸按键状态、蓝牙状态，下方3个按键状态、红外传感器状态
            Sta_Robot_Pubbo_2.key_ON_sta = ((data[index] & BIT0) > 0) ? 1 : 0;
            Sta_Robot_Pubbo_2.key_1_sta = ((data[index] & BIT1) > 0) ? 1 : 0;
            Sta_Robot_Pubbo_2.key_2_sta = ((data[index] & BIT2) > 0) ? 1 : 0;

            Sta_Robot_Pubbo_2.Bt_sta = ((data[index] & BIT3) > 0) ? 1 : 0;

            Sta_Robot_Pubbo_2.TP1_sta = ((data[index] & BIT4) > 0) ? 1 : 0;
            Sta_Robot_Pubbo_2.TP2_sta = ((data[index] & BIT5) > 0) ? 1 : 0;
            //BIT6
            //BIT7
            index++;

            //Bt_Analyze_Package(Sta_Robot_Pubbo_2.remote_key);

            // 31,32 麦克风
            Sta_Robot_Pubbo_2.MIC_1 = data[index]; index++;  // 
            Sta_Robot_Pubbo_2.MIC_2 = data[index]; index++;  // 

            // 33,34 红外传感器
            Sta_Robot_Pubbo_2.IRdis_1 = data[index]; index++;  // 
            Sta_Robot_Pubbo_2.IRdis_2 = data[index]; index++;  // 

            // 35,36 光照亮度
            Sta_Robot_Pubbo_2.Lumin_1 = data[index]; index++;  // 
            Sta_Robot_Pubbo_2.Lumin_2 = data[index]; index++;  // 

            // 37,38,39,40 点读笔,信号，流水号
            temp_s32 = (Int32)(data[index++] << 24 | data[index++] << 16 | data[index++] << 8 | data[index++]);

            Sta_Robot_Pubbo_2.On_SIG = ((temp_s32 & BIT31) > 0) ? true : false;
            Sta_Robot_Pubbo_2.OID_code = (OID_code_em)(temp_s32 & 0x7ffffff);
            Sta_Robot_Pubbo_2.OID_seq = (temp_s32 >> 27) & 0x0F;

            // 41,42, 43,44 点读笔坐标, 45,流水号
            temp_s16 = (Int16)(data[index++] << 8 | data[index++]);
            Sta_Robot_Pubbo_2.OID_Pos_X = temp_s16;

            temp_s16 = (Int16)(data[index++] << 8 | data[index++]);
            Sta_Robot_Pubbo_2.OID_Pos_Y = temp_s16;

            Sta_Robot_Pubbo_2.OID_Pos_count = data[index++];

            /* 46,47 点读笔角度，高6位流水号，低9位角度 */
            temp_s32 = (Int32)(data[index++] << 8 | data[index++]);
            Sta_Robot_Pubbo_2.OID_Angle = temp_s32 & 0x1ff;
            Sta_Robot_Pubbo_2.OID_Angle_count = temp_s32 >> 10;

            /* 48 小车位置 */
            temp = data[index++];
            Sta_Robot_Pubbo_2.Car_Pos_X = temp >> 4;
            Sta_Robot_Pubbo_2.Car_Pos_Y = temp & 0xf0;

            // 49 emoji_id
            Sta_Robot_Pubbo_2.emoji_id = (emoji_id)data[index]; index++;  // 

            // 50 进度条
            Sta_Robot_Pubbo_2.Pag_arg = data[index]; index++;  // 

            // 51 一些配置参数
            temp = data[index]; index++;    // 
            Sta_Robot_Pubbo_2.BLE_Enable = ((temp & BIT0) > 0) ? 1 : 0;//蓝牙通信开关
            Sta_Robot_Pubbo_2.ASR_Enable = ((temp & BIT1) > 0) ? 1 : 0;//语音识别开关
            Sta_Robot_Pubbo_2.Teach_Enable = ((temp & BIT2) > 0) ? 1 : 0;//教学开关
            Sta_Robot_Pubbo_2.Rmt_sped = (temp >> 6) & 0x03;      // 遥控速度

            // 52 一些配置参数
            temp = data[index]; index++;    // 
            Sta_Robot_Pubbo_2.voice_vol = temp & 0x03;//音量

            Sta_Robot_Pubbo_2.OID_Fault = ((temp & BIT7) > 0) ? true : false;

            // 53 扩展件连接状态
            temp = data[index]; index++;    // 
            Sta_Robot_Pubbo_2.LCD_emoji_online = ((temp & BIT0) > 0) ? 1 : 0;    // 萌趣屏在线
            Sta_Robot_Pubbo_2.LCD_AI_online = ((temp & BIT1) > 0) ? 1 : 0;    // 智趣屏在线

            Sta_Robot_Pubbo_2.IIC_Power = ((temp & BIT4) > 0) ? 1 : 0;    // IIC供电

            Sta_Robot_Pubbo_2.frame_seq++;//接收统计
        }

        /* 普通屏RspAskSta_Robot_Master结构体 */
        public struct Com_B_RspAskSta_Screen_t
        {
            public int APD_Lux;// 0 亮度 lux
            public int APD_Prox;// 1 距离 dist
            public int motor_pwm;// 2 电机
            public int motor_current;// 3 4 电流

            public ASR_res_em ASR_res;// 5 语音识别 ASR
            public int ASR_count;// 6 语音识别 流水号  ASR

            public int frame_count;
        };
        public static Com_B_RspAskSta_Screen_t Sta_Screen;

        public static void CMD_Fun_RspAskSta_Screen(byte[] data, long len)
        {
            int8 temp_s8;

            Sta_Screen.frame_count++;

            Sta_Screen.APD_Lux          = data[0];              // 0 亮度 lux
            Sta_Screen.APD_Prox         = data[1];              // 1 距离 dist
            Sta_Screen.motor_pwm        = (int)data[2];         // 2 电机
            Sta_Screen.motor_current    = data[3]<<8 | data[4]; // 3 4 电流
            Sta_Screen.ASR_res          = (ASR_res_em)data[5];  // 5 语音识别 ASR
            Sta_Screen.ASR_count        = data[6];              // 6 语音识别 流水号  ASR
        }


        /* AI屏RspAskSta_Robot_Master结构体 */
        public struct Com_B_RspAskSta_Screen_AI_t
        {
            public int motor_pwm;// 2 电机
            public int motor_current;// 3 4 电流

            public int User_operate;

            public ASR_res_em ASR_res;// 5 语音识别 ASR
            public int ASR_count;// 6 语音识别 流水号  ASR

            public IMR_res_em IMR_res;// 5 语音识别 ASR
            public int IMR_count;// 6 语音识别 流水号  ASR

            public int frame_count;
        };

        /* AI屏 */
        public static Com_B_RspAskSta_Screen_AI_t Sta_Screen_AI;
        public static void CMD_Fun_RspAskSta_Screen_AI(byte[] data, long len)
        {
            int8 temp_s8;

            Sta_Screen_AI.frame_count++;

            Sta_Screen_AI.User_operate = data[0];

            Sta_Screen_AI.ASR_res = (ASR_res_em)data[1];  // 5 语音识别 ASR
            Sta_Screen_AI.ASR_count = data[2];              // 6 语音识别 流水号  ASR

            Sta_Screen_AI.IMR_res = (IMR_res_em)data[3];  // 5 语音识别 ASR
            Sta_Screen_AI.IMR_count = data[4];              // 6 语音识别 流水号  ASR
        }

        /***********************************************************************
         * SET
         ***********************************************************************/
        public static RES_em CMD_Fun_Set(Role_em Role_TX, byte[] data, int len)
        {

            return RES_em.RES_Ok;
        }


        /***********************************************************************
         * RT_SET
         ***********************************************************************/
        public static RES_em CMD_Fun_Rmt_STA(Role_em Role_TX, byte[] data, int len)
        {
            BtRmt.RmtVersion0 = data[0];
            BtRmt.RmtVersion1 = data[1];
            BtRmt.RmtVersion_ok = 1;

            Form_main.form_main.textBox_接收_add("Rmt_Version:"+ BtRmt.RmtVersion0.ToString()+ BtRmt.RmtVersion1.ToString() );

            return RES_em.RES_default;
        }

        /***********************************************************************
         * 蓝牙状态
         ***********************************************************************/
        public static RES_em CMD_Fun_BT_STA(Role_em Role_TX, byte[] data, int len)
        {
            BtRmt.count++;

            // 1.连接状态
            BtRmt.slave_sta = data[0];                  

            // 2.
            BtRmt.MAC = data[1].ToString("X2") + ":" +
                        data[2].ToString("X2") + ":" +
                        data[3].ToString("X2") + ":" +
                        data[4].ToString("X2") + ":" +
                        data[5].ToString("X2") + ":" +
                        data[6].ToString("X2");

            // 3.蓝牙名称
            int i;
            byte[] Name_arr = new byte[11];
            for (i = 0; i < 11; i++)
            {
                Name_arr[i] = data[7+i];
            }
            BtRmt.Name = System.Text.Encoding.Default.GetString(Name_arr);

            // 4.版本号
            BtRmt.Version0 = data[len - 2];
            BtRmt.Version1 = data[len - 1];

            return RES_em.RES_default;
        }

        /* 遥控器 结构体 */
        public struct BtRemote_t
        {
            public int slave_sta;      // 已连接

            /* MAC */
            public string MAC;         // 蓝牙地址

            /* 名称 */
            public string Name;

            public int Version0;
            public int Version1;

            /* 版本 */
            public int RmtVersion0;
            public int RmtVersion1;
            public int RmtVersion_ok;

            /* 帧统计 */
            public UInt32 count;

            /************** 遥控器 ***************/
            /* 按键 */
            public int Key_1;
            public int Key_2;
            public int Key_3;
            public int Key_4;

            public int Key_up;
            public int Key_dw;
            public int Key_lf;
            public int Key_rt;
            public int Key_LM;

            public int Key_A;
            public int Key_B;
            public int Key_C;
            public int Key_D;
            public int Key_RM;

            public int Key_run;
            public int Key_OK;
        };
        public static BtRemote_t BtRmt;

        /* 脑电波 事件枚举 */
        public enum Brain_Wave_Event_em
        {
            BWE_None = 0,       // 无事件
            BWE_head_down,      // 低头
            BWE_head_up,        // 抬头
            BWE_head_left,      // 左摇头
            BWE_head_right,     // 右摇头
            BWE_head_off_left,  // 左偏头
            BWE_head_off_right,	// 右偏头
        };

        /* 脑电波 结构体 */
        public struct Brain_Wave_t
        {
            public int signal_level, focus, relaxed;   // 信号质量，专注度，放松度

            public double angle_x, angle_y, angle_z;    // 欧拉角
            public double acc_x, acc_y, acc_z;          // 加速度
            public double gyro_x, gyro_y, gyro_z;       // 陀螺仪

            public Brain_Wave_Event_em Event;          // 事件
            public int Event_count;                    // 事件累计

            public int touch;                           // 触摸状态

            public double voltage;                     // 电压

            public int time_last;
            public int count;
        };
        public static Brain_Wave_t Brain_Wave;

        /* 点读笔 心跳包携带的状态机 */
        public enum OID_Mode_em
        {
            OID_Mode_desktop = 0x00,    //	综合模式（开机默认）
            OID_Mode_Idle,
            OID_Mode_ASR,
            OID_Mode_Magic,

            OID_Mode_find_old,
            OID_Mode_ble_scan,

            OID_Mode_PWER_ON,
            OID_Mode_PWER_OFF,

            OID_Mode_LOW_BAT,
            OID_Mode_LOW_BAT_PWER_OFF,
            OID_Mode_charge_not_ON,
            OID_Mode_charge_full_not_ON,

            OID_Mode_unknow = 255,
        };

        public enum OID_key_event_em
        {
            Key_None = 0,

            Key_ON,
            Key_ON_L,

            Key_BLE,
            Key_BLE_L,

            Key_JOY,
            Key_JOY_L,


            Key_ASR,
            Key_ASR_L,

            Key_Magic,
            Key_Magic_L,

            Key_Start,
            Key_Start_L,

            Key_Stop,
            Key_Stop_L,
        };

        /* 识别结果枚举 */
        public enum imu_event_em
        {
            imu_e_None = 0, // none

            // 上下左右
            // ↖ ↑ ↗
            // ← 5 → 
            // ↙ ↓ ↘
            ie_7, ie_上, ie_9,
            ie_左,       ie_右,
            ie_1, ie_下, ie_3,

            // 前后
            ie_前, ie_后,
            ie_圆, ie_框, ie_勾,
        };

        /* 点读笔数据包结构体 */
        public struct OID_Pen_t
        {
            public OID_Mode_em mode;						// 模式
            public int  Key_ON_sta,
                        Key_BLE_sta,
                        Key_JOY_sta,

                        Key_ASR_sta,
                        Key_Magic_sta,
                        Key_Start_sta,
                        Key_Stop_sta;

            public OID_key_event_em Key_e;					// 按键事件
            public int Key_e_count;

            public int Joy_X, Joy_Y;					// 遥感 -100~0~100

            public int imu_X, imu_Y, imu_Z;			    // 欧拉角
            public int accel_X, accel_Y, accel_Z;		// 加速度
            public int gyro_X, gyro_Y, gyro_Z;		    // 陀螺仪

            public imu_event_em imu_event;
            public int imu_event_count;		            // 陀螺仪事件

            public OID_code_em OID_code; 					// 点读笔事件
            public int OID_count;

            public int OID_Pos_X, OID_Pos_Y, OID_Pos_count;
            public int OID_Angle, OID_Angle_count;

            public ASR_res_em ASR_res;					// 语音识别事件
            public int ASR_count;

            public double Vol_batt;				// 电池电压
            public int Charg_in;

            public int time_last;
            public int count;
        };
        public static OID_Pen_t OID_Pen;


        public static RES_em CMD_Fun_RT_set(Role_em Role_TX, byte[] data, int len)
        {
            BtRmt.count++;
            RES_em res;

            switch (Role_TX)
            {
//               case Role_Phone_bt          : res = CMD_Fun_RT_set_Remote_1(Role_TX, data, len); break;// 手机APP
                case Role_em.Role_Remote_1  : res = CMD_Fun_RT_set_Remote_1(Role_TX, data, len);   break;// 遥控器1
//               case Role_Remote_2: res = CMD_Fun_RT_set_Remote_2(Role_TX, data, len); break;// 遥控器2
//               case Role_Remote_3: res = CMD_Fun_RT_set_Remote_3(Role_TX, data, len); break;// 遥控器3

//                case Role_Phone_WiFi: break;// 手机APP_wifi
//                case Role_PC_USB: break;// 电脑
//                case Role_PC_BLE: break;// 电脑蓝牙

                case Role_em.Role_Brain_Wave: res = CMD_Fun_RT_set_Brain_Wave(Role_TX, data, len); break;// 脑电波
                case Role_em.Role_OID_Pen:    res = CMD_Fun_RT_set_OID_Pen(Role_TX, data, len); break;// 点读笔
                
                default: res = RES_em.RES_no_permission; break;
            }

            return res;
        }

        /* 遥控器 数据帧 */
        public static RES_em CMD_Fun_RT_set_Remote_1(Role_em Role_TX, byte[] data, int len)
        {
            //	if( len >= 2 )
            {
                BtRmt.Key_up = ((data[0] & BIT0) > 0) ? 1 : 0;// up
                BtRmt.Key_dw = ((data[0] & BIT1) > 0) ? 1 : 0;// dw
                BtRmt.Key_lf = ((data[0] & BIT2) > 0) ? 1 : 0;// lf
                BtRmt.Key_rt = ((data[0] & BIT3) > 0) ? 1 : 0;// rt

                BtRmt.Key_D = ((data[0] & BIT4) > 0) ? 1 : 0;// up_r
                BtRmt.Key_A = ((data[0] & BIT5) > 0) ? 1 : 0;// dw_r
                BtRmt.Key_C = ((data[0] & BIT6) > 0) ? 1 : 0;// lf_r
                BtRmt.Key_B = ((data[0] & BIT7) > 0) ? 1 : 0;// rt_r

                BtRmt.Key_RM = ((data[1] & BIT0) > 0) ? 1 : 0;// ok_r
                BtRmt.Key_LM = ((data[1] & BIT1) > 0) ? 1 : 0;// ok_l

                BtRmt.Key_1 = ((data[1] & BIT2) > 0) ? 1 : 0;
                BtRmt.Key_2 = ((data[1] & BIT3) > 0) ? 1 : 0;
                BtRmt.Key_3 = ((data[1] & BIT4) > 0) ? 1 : 0;
                BtRmt.Key_4 = ((data[1] & BIT5) > 0) ? 1 : 0;

                BtRmt.Key_run = ((data[1] & BIT6) > 0) ? 1 : 0;
                BtRmt.Key_OK = ((data[1] & BIT7) > 0) ? 1 : 0;
            }

#if false
            /* 摇杆 */
            if (len >= 4)
            {
                BtRmt.Stick_L_lr = data[2];     // 摇杆码
                BtRmt.Stick_L_ud = data[3];     // 摇杆码
            }
            else
            {
                BtRmt.Stick_L_lr = 0;           // 摇杆码
                BtRmt.Stick_L_ud = 0;           // 摇杆码
            }

            if (len >= 6)
            {
                BtRmt.Stick_R_lr = data[4];     // 摇杆码
                BtRmt.Stick_R_ud = data[5];     // 摇杆码
            }
            else
            {
                BtRmt.Stick_R_lr = 0;           // 摇杆码
                BtRmt.Stick_R_ud = 0;           // 摇杆码
            }
#endif
            return RES_em.RES_default;
        }

        /* 脑电波 数据帧 */
        public static RES_em CMD_Fun_RT_set_Brain_Wave(Role_em Role_TX, byte[] data, int len)
        {
            Int16 temp_s16;
            int temp;

            // 信号质量，专注度，放松度
            Brain_Wave.signal_level = 200 - data[0];
            Brain_Wave.focus = data[1];
            Brain_Wave.relaxed = data[2];

            // 欧拉角
            temp_s16 = (Int16)(data[4] << 8 | data[3]);
            Brain_Wave.angle_y = (double)temp_s16 / 10;
            temp_s16 = (Int16)(data[6] << 8 | data[5]);
            Brain_Wave.angle_x = (double)temp_s16 / 10;
            temp_s16 = (Int16)(data[8] << 8 | data[7]);
            Brain_Wave.angle_z = (double)temp_s16 / 10;

            // 加速度
            temp_s16 = (Int16)(data[10] << 8 | data[9]);
            Brain_Wave.acc_x = (double)temp_s16 / 10;
            temp_s16 = (Int16)(data[12] << 8 | data[11]);
            Brain_Wave.acc_y = (double)temp_s16 / 10;
            temp_s16 = (Int16)(data[14] << 8 | data[13]);
            Brain_Wave.acc_z = (double)temp_s16 / 10;

            // 陀螺仪
            temp_s16 = (Int16)(data[16] << 8 | data[15]);
            Brain_Wave.gyro_x = (double)temp_s16 / 10;
            temp_s16 = (Int16)(data[18] << 8 | data[17]);
            Brain_Wave.gyro_y = (double)temp_s16 / 10;
            temp_s16 = (Int16)(data[20] << 8 | data[19]);
            Brain_Wave.gyro_z = (double)temp_s16 / 10;

            // 状态
            Brain_Wave.touch = ((data[21] & BIT0) > 0) ? 1 : 0;

            // 事件
            Brain_Wave.Event        = (Brain_Wave_Event_em)data[22];
	        Brain_Wave.Event_count 	= data[23];

            // 电压
            temp = (int)data[24];
            Brain_Wave.voltage 		= 2.0 + 0.01 * (float)(temp);

            // 帧统计
            Brain_Wave.count++;
            Brain_Wave.time_last = 0;

            return RES_em.RES_default;
        }

        /* 点读笔 数据帧 */
        public static RES_em CMD_Fun_RT_set_OID_Pen (Role_em Role_TX, byte[] data, int len)
        {
            int i = 0;
            Int16 temp_s16;
            Int32 temp_s32;
            int temp;

            /* 模式 */
            OID_Pen.mode = (OID_Mode_em)data[i++];

            /* 按键状态 */
            OID_Pen.Key_ON_sta    = ((data[i] & BIT0) > 0) ? 1 : 0;
            OID_Pen.Key_BLE_sta   = ((data[i] & BIT1) > 0) ? 1 : 0;
            OID_Pen.Key_JOY_sta   = ((data[i] & BIT2) > 0) ? 1 : 0;

            OID_Pen.Key_ASR_sta   = ((data[i] & BIT3) > 0) ? 1 : 0;
            OID_Pen.Key_Magic_sta = ((data[i] & BIT4) > 0) ? 1 : 0;
            OID_Pen.Key_Start_sta = ((data[i] & BIT5) > 0) ? 1 : 0;
            OID_Pen.Key_Stop_sta  = ((data[i] & BIT6) > 0) ? 1 : 0; i++;

            /* 按键事件8bit = 高2bit流水号 + 低6bit按键码 */
            OID_Pen.Key_e = (OID_key_event_em)(data[i] & 0x3f);
            OID_Pen.Key_e_count = data[i] >> 6;
            i++;

            /* 摇杆 */
            OID_Pen.Joy_X = data[i++];
            OID_Pen.Joy_Y = data[i++];
            OID_Pen.Joy_X -= 100;
            OID_Pen.Joy_Y -= 100;

            /* 陀螺仪 */
            temp_s16 = (Int16)(data[i++] << 8 | data[i++]);
            OID_Pen.imu_X = temp_s16;
            temp_s16 = (Int16)(data[i++] << 8 | data[i++]);
            OID_Pen.imu_Y = temp_s16;
            temp_s16 = (Int16)(data[i++] << 8 | data[i++]);
            OID_Pen.imu_Z = temp_s16;

            temp_s16 = (Int16)(data[i++] << 8 | data[i++]);
            OID_Pen.accel_X = temp_s16;
            temp_s16 = (Int16)(data[i++] << 8 | data[i++]);
            OID_Pen.accel_Y = temp_s16;
            temp_s16 = (Int16)(data[i++] << 8 | data[i++]);
            OID_Pen.accel_Z = temp_s16;

            temp_s16 = (Int16)(data[i++] << 8 | data[i++]);
            OID_Pen.gyro_X = temp_s16;
            temp_s16 = (Int16)(data[i++] << 8 | data[i++]);
            OID_Pen.gyro_Y = temp_s16;
            temp_s16 = (Int16)(data[i++] << 8 | data[i++]);
            OID_Pen.gyro_Z = temp_s16;

            /* 陀螺仪事件 */
            OID_Pen.imu_event = (imu_event_em)data[i++]; 
            OID_Pen.imu_event_count = data[i++];

            /* 点读笔事件 */
            temp_s32 = (Int32)(data[i++] << 16 | data[i++] << 8 | data[i++]);
            OID_Pen.OID_code = (OID_code_em)temp_s32;
            OID_Pen.OID_count = data[i++];

            /* 点读笔坐标 */
            temp_s16 = (Int16)(data[i++] << 8 | data[i++]);
            OID_Pen.OID_Pos_X = temp_s16;

            temp_s16 = (Int16)(data[i++] << 8 | data[i++]);
            OID_Pen.OID_Pos_Y = temp_s16;

            OID_Pen.OID_Pos_count = data[i++];

            /* 点读笔角度，高6位流水号，低9位角度 */
            temp_s32 = (Int32)(data[i++] << 8 | data[i++]);
            OID_Pen.OID_Angle = temp_s32 & 0x1ff;
            OID_Pen.OID_Angle_count = temp_s32 >> 10;

            /* 语音事件 */
            OID_Pen.ASR_res = (ASR_res_em)data[i++];
            OID_Pen.ASR_count = data[i++];

            /* 电池电压 = 3.00 + 0.01*(byte&0x7f);	取值范围 3.00~4.28 */
            temp_s16 = (Int16)(data[i] & 0x7f);
            OID_Pen.Vol_batt = 3.00 + 0.01 * (double)(temp_s16);
            OID_Pen.Charg_in = (data[i] & 0x80)==0 ? 0:1;         i++;

            // 帧统计
            OID_Pen.count++;
            OID_Pen.time_last = 0;

            return RES_em.RES_default;
        }

        public static RES_em CMD_Fun_Prog_bt(Role_em Role_TX, byte[] data, int len)
        {

            return RES_em.RES_Ok;
        }


        /***********************************************************************
         * text
         ***********************************************************************/
        public static RES_em CMD_Fun_text(Role_em Role_TX, byte[] data, int len)
        {
            string text = "";

            text = System.Text.Encoding.Default.GetString(data, 0, len);

            Form_main.Text_script_insert(text);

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

