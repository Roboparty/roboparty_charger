using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using static 移动机器人上位机.COM_B;

namespace 移动机器人上位机
{
    class OID_jigsaw
    {

        /* 识别结果枚举 */
        public enum OID_code_em
        {
            Code_Begin = 18001, //	开始编程
            Running = 18002,    //	开始运行
            Stop_Running = 18003,   //	停止运行

            C_18004 = 18004,
            C_18005 = 18005,
            C_18006 = 18006,
            C_18007 = 18007,
            C_18009 = 18009,
            C_18101 = 18101,

            go_forward = 18102, //	前进
            go_backward = 18103,    //	后退
            turn_left = 18104,  //	左转
            turn_right = 18105, //	右转

            C_18106 = 18106,
            C_18107 = 18107,
            C_18108 = 18108,
            C_18109 = 18109,
            C_18110 = 18110,
            C_18111 = 18111,
            C_18112 = 18112,
            C_18113 = 18113,
            C_18114 = 18114,
            C_18115 = 18115,
            C_18116 = 18116,
            C_18117 = 18117,
            C_18118 = 18118,
            C_18119 = 18119,
            C_18120 = 18120,

            Num_1 = 18201,  //	数字1
            Num_2 = 18202,  //	数字2
            Num_3 = 18203,  //	数字3
            Num_4 = 18204,  //	数字4
            Num_5 = 18205,  //	数字5
            Num_6 = 18206,  //	数字6
            Num_7 = 18207,  //	数字7
            Num_8 = 18208,  //	数字8
            Num_9 = 18209,  //	数字9
            Num_10 = 18210, //	数字10

            Num_1_4 = 18221,    //	数字1/4
            Num_1_2 = 18222,    //	数字1/2
            Num_3_4 = 18223,    //	数字3/4

            Num_random = 18224, //	随机数

            Angle_30 = 18231,   //	角度
            Angle_36 = 18232,   //	角度
            Angle_45 = 18233,   //	角度
            Angle_60 = 18234,   //	角度
            Angle_72 = 18235,   //	角度
            Angle_108 = 18236,  //	角度
            Angle_120 = 18237,  //	角度
            Angle_144 = 18238,  //	角度
            Angle_150 = 18239,  //	角度
            Angle_135 = 18240,  //	角度

            Repeat_While = 18301, // 无限循环开始
            Repeat_End = 18302, // 循环结束
            Repeat_For = 18303, // 循环开始

            Repeat_until = 18305,  // 循环直到

            Wait_until = 18307, // 等待直到

            C_18308 = 18308,  //	检测到障碍物
            C_18309 = 18309,  //	检测不到障碍物

            Wait_time = 18310,  //	等待时间

            C_18311 = 18311,  //
            C_18312 = 18312,  //
            C_18313 = 18313,  //
            C_18314 = 18314,  //

            C_18401 = 18401,  //
            C_18402 = 18402,  //

            LED_on = 18403, //	亮灯
            LED_red = 18404,    //	亮红色
            LED_green = 18405,  //	亮绿色
            LED_blue = 18406,   //	亮蓝色
            LED_yellow = 18407, //	亮黄色
            LED_cyan = 18408,   //	亮青色
            LED_orange = 18409, //	亮橙色
            LED_purple = 18410, //	亮紫色
            LED_off = 18411,    //	关灯

            C_18412 = 18412,  //
            C_18413 = 18413,  //

            Piano_1 = 18421,    //	钢琴1
            Piano_2 = 18422,    //	钢琴2
            Piano_3 = 18423,    //	钢琴3
            Piano_4 = 18424,    //	钢琴4
            Piano_5 = 18425,    //	钢琴5
            Piano_6 = 18426,    //	钢琴6
            Piano_7 = 18427,    //	钢琴7

            Voice_hi = 18431,   //	播报你好
            Voice_welcome = 18432,  //	播报欢迎
            Voice_thanks = 18433,   //	播报谢谢
            Voice_care = 18434, //	播报请
            Voice_bye = 18435,  //	播报再见
            Voice_duck = 18436, //	播报鸭子叫
            Voice_bird = 18437, //	播报鸟叫
            Voice_horse = 18438,    //	播报马叫
            Voice_sheep = 18439,    //	播报羊叫
            Voice_cat = 18440,  //	播报猫叫
            Voice_dog = 18441,  //	播报狗叫
            Voice_cow = 18442,  //	播报牛叫
            Voice_dinosaur = 18443, //	播报恐龙叫
            Voice_chicken = 18444,  //	播报鸡叫
            Voice_plane = 18445,    //	播报飞机声
            Voice_helicopter = 18446,   //	播报螺旋桨声
            Voice_didi = 18447, //	播报汽车鸣笛
            Voice_car = 18448,  //	播报汽车启动
            Voice_tank = 18449, //	播报坦克声
            Voice_gunfire = 18450,  //	播报坦克开炮
            Voice_heart = 18451,    //	播报心跳声
            Voice_haha = 18452, //	播报哈哈
            Voice_wow = 18453,  //	播报哇哦
            Voice_whistle = 18454,  //	播报吹口哨

            // pubbo扩展
            Head_up = 18801,  //	抬头
            Head_dw = 18802,  //	低头

            While_obstacle = 18803,  //	循环直到有障碍
            While_no_obstacle = 18804,  //	循环直到无障碍
            Wait_obstacle = 18805,  //	等待直到有障碍
            Wait_no_obstacle = 18806,  //	等待直到无障碍

            Voice_110 = 18807,  //	警车声
            Voice_120 = 18808,  //	救护车声
            Voice_119 = 18809,  //	消防车声
            Turn_around = 18810,  //	掉头

            OID_code_max = 0xfffffff,
        };

        /// <summary>
        /// OID 拼图功能枚举
        /// </summary>
        public enum OID_Jigsaw_Enum
        {
            OGJP_None               = 0,        // 无功能
            OGJP_终点,							// 终点
            OGJP_起点,							// 起点
            OGJP_道路,							// 道路
            OGJP_说HI,							// 遇到朋友说你好
            OGJP_开炮,							// 开炮击破石头
            OGJP_照明,							// 亮黄灯照明
            OGJP_牛叫,							// 发出牛叫声
            OGJP_蛋糕,							// 获得蛋糕
            OGJP_跳舞,							// 跳舞
            OGJP_星星,							// 获得星星贴纸
        }

        /// <summary>
        /// OID 拼图坐标与功能结构体
        /// </summary>
        public class OID_Jigsaw_List_Item
        {
            public OID_Jigsaw_Enum Fun { get; set; }          // 功能
            public int RecX1 { get; set; }               // 矩形左上角X坐标
            public int RecY1 { get; set; }               // 矩形左上角Y坐标
            public int RecX2 { get; set; }               // 矩形右下角X坐标
            public int RecY2 { get; set; }               // 矩形右下角Y坐标
            public string Text { get; set; }                // 功能字符串描述

            public OID_Jigsaw_List_Item(OID_Jigsaw_Enum fun, int x1, int y1, int x2, int y2)
            {
                Fun = fun;
                RecX1 = x1;
                RecY1 = y1;
                RecX2 = x2;
                RecY2 = y2;
            }
        }

        /// <summary>
        /// OID 拼图功能类
        /// </summary>
        public class OID_Jigsaw
        {
            // OID 拼图坐标与功能对照表，此表从产品经理那里生成复制过来
            private static readonly OID_Jigsaw_List_Item[] OIDJigsawList = new OID_Jigsaw_List_Item[]
            {
            // 功能						坐标范围 x1,y1			x2,y2				
            new OID_Jigsaw_List_Item(OID_Jigsaw_Enum.OGJP_终点,	0, 582,   159, 739 ),	// 终点
            new OID_Jigsaw_List_Item(OID_Jigsaw_Enum.OGJP_起点,	0, 740,   159, 897 ),	// 起点
            new OID_Jigsaw_List_Item(OID_Jigsaw_Enum.OGJP_道路,	0, 898,   159, 1055),	// 道路
            new OID_Jigsaw_List_Item(OID_Jigsaw_Enum.OGJP_说HI,	0, 1056,  159, 1213),	// 遇到朋友说你好
            new OID_Jigsaw_List_Item(OID_Jigsaw_Enum.OGJP_开炮,	0, 1214,  159, 1371),	// 开炮击破石头
            new OID_Jigsaw_List_Item(OID_Jigsaw_Enum.OGJP_照明,	0, 1372,  159, 1529),	// 亮黄灯照明
            new OID_Jigsaw_List_Item(OID_Jigsaw_Enum.OGJP_牛叫,	0, 1530,  159, 1687),	// 发出牛叫声
            new OID_Jigsaw_List_Item(OID_Jigsaw_Enum.OGJP_蛋糕,	0, 1688,  159, 1845),	// 获得蛋糕
            new OID_Jigsaw_List_Item(OID_Jigsaw_Enum.OGJP_跳舞,	0, 1846,  159, 2003),	// 跳舞
            new OID_Jigsaw_List_Item(OID_Jigsaw_Enum.OGJP_星星,	0, 2004,  159, 2161),	// 获得星星贴纸
            };

            /// <summary>
            /// 判断某点是否在矩形框内
            /// </summary>
            /// <param name="px">待检测点的X坐标</param>
            /// <param name="py">待检测点的Y坐标</param>
            /// <param name="recX1">矩形第一个角点X坐标</param>
            /// <param name="recY1">矩形第一个角点Y坐标</param>
            /// <param name="recX2">矩形第二个角点X坐标</param>
            /// <param name="recY2">矩形第二个角点Y坐标</param>
            /// <returns>true-点在矩形内; false-点在矩形外</returns>
            private static bool PointIfInRectangle(int px, int py,
                                                    int recX1, int recY1,
                                                    int recX2, int recY2)
            {
                // 确保 recX1 <= recX2 且 recY1 <= recY2（处理不同方向的矩形定义）
                int minX = Math.Min(recX1, recX2);
                int maxX = Math.Max(recX1, recX2);
                int minY = Math.Min(recY1, recY2);
                int maxY = Math.Max(recY1, recY2);

                // 判断点是否在矩形范围内（包含边界）
                return (px >= minX && px <= maxX && py >= minY && py <= maxY);
            }


            /// <summary>
            /// 判断机器人是否落在拼图内，并返回拼图功能
            /// </summary>
            /// <param name="oidX">X坐标</param>
            /// <param name="oidY">Y坐标</param>
            /// <returns>拼图功能枚举</returns>
            public static OID_Jigsaw_Enum OID_Jigsaw_Cheak_Fun(int oidX, int oidY)
            {
                // 使用查表法，判断坐标是否在某个拼图功能的矩形范围内
                foreach (var item in OIDJigsawList)
                {
                    if (PointIfInRectangle(oidX, oidY, item.RecX1, item.RecY1, item.RecX2, item.RecY2))
                    {
                        return item.Fun;  // 返回对应的拼图功能
                    }
                }

                return OID_Jigsaw_Enum.OGJP_None;  // 如果没有匹配到任何拼图区域，返回无功能
            }
        }



        public static System.Drawing.Image Get_jigsaw_Image(OID_Jigsaw_Enum Jigsaw)
        {
            string path = "./image/OID_jigsaw/";

            path += Jigsaw.ToString();

            path += ".png";
            System.Drawing.Image image = System.Drawing.Image.FromFile(path);
            return image;
        }


        /*
         * 传入OID码，返回对应的图片
         */
        public static System.Drawing.Image Get_OID_code_Image(OID_code_em oID_code)
        {
            string path = "./image/Prog_Card/";

            switch (oID_code)
            {
                case OID_code_em.Code_Begin: path += "0"; break;     //	开始编程
                case OID_code_em.Running: path += "Running"; break;    //	开始运行
                case OID_code_em.Stop_Running: path += "Stop_Running"; break;   //	停止运行

                //                case OID_code_em.C_18004: path += "null"; break;
                //                case OID_code_em.C_18005: path += "null"; break;
                //                case OID_code_em.C_18006: path += "null"; break;
                //                case OID_code_em.C_18007: path += "null"; break;
                //                case OID_code_em.C_18009: path += "null"; break;
                //                case OID_code_em.C_18101: path += "null"; break;

                case OID_code_em.go_forward: path += "4"; break;    //	前进
                case OID_code_em.go_backward: path += "5"; break;   //	后退
                case OID_code_em.turn_left: path += "6"; break;     //	左转
                case OID_code_em.turn_right: path += "7"; break;    //	右转

                //                case OID_code_em.C_18106: path += "null"; break;
                //                case OID_code_em.C_18107: path += "null"; break;
                //                case OID_code_em.C_18108: path += "null"; break;
                //                case OID_code_em.C_18109: path += "null"; break;
                //                case OID_code_em.C_18110: path += "null"; break;
                //                case OID_code_em.C_18111: path += "null"; break;
                //                case OID_code_em.C_18112: path += "null"; break;
                //                case OID_code_em.C_18113: path += "null"; break;
                //                case OID_code_em.C_18114: path += "null"; break;
                //                case OID_code_em.C_18115: path += "null"; break;
                //                case OID_code_em.C_18116: path += "null"; break;
                //                case OID_code_em.C_18117: path += "null"; break;
                //                case OID_code_em.C_18118: path += "null"; break;
                //                case OID_code_em.C_18119: path += "null"; break;
                //                case OID_code_em.C_18120: path += "null"; break;

                case OID_code_em.Num_1: path += "64"; break;     //	数字1
                case OID_code_em.Num_2: path += "65"; break;     //	数字2
                case OID_code_em.Num_3: path += "66"; break;     //	数字3
                case OID_code_em.Num_4: path += "67"; break;     //	数字4
                case OID_code_em.Num_5: path += "68"; break;     //	数字5
                case OID_code_em.Num_6: path += "69"; break;     //	数字6
                case OID_code_em.Num_7: path += "70"; break;     //	数字7
                case OID_code_em.Num_8: path += "71"; break;     //	数字8
                case OID_code_em.Num_9: path += "72"; break;     //	数字9
                case OID_code_em.Num_10: path += "73"; break;    //	数字10

                case OID_code_em.Num_1_4: path += "null"; break;   //	数字1/4
                case OID_code_em.Num_1_2: path += "null"; break;   //	数字1/2
                case OID_code_em.Num_3_4: path += "null"; break;   //	数字3/4

                case OID_code_em.Num_random: path += "63"; break;    //	随机数

                case OID_code_em.Angle_30: path += "null"; break;  //	角度
                case OID_code_em.Angle_36: path += "null"; break;  //	角度
                case OID_code_em.Angle_45: path += "null"; break;  //	角度
                case OID_code_em.Angle_60: path += "null"; break;  //	角度
                case OID_code_em.Angle_72: path += "null"; break;  //	角度
                case OID_code_em.Angle_108: path += "null"; break;     //	角度
                case OID_code_em.Angle_120: path += "null"; break;     //	角度
                case OID_code_em.Angle_144: path += "null"; break;     //	角度
                case OID_code_em.Angle_150: path += "null"; break;     //	角度
                case OID_code_em.Angle_135: path += "null"; break;     //	角度

                case OID_code_em.Repeat_While: path += "51"; break;  // 无限循环开始	
                case OID_code_em.Repeat_End: path += "57"; break;    // 循环结束	
                case OID_code_em.Repeat_For: path += "52"; break;    // 循环开始	

                case OID_code_em.Repeat_until: path += "53"; break;  // 循环直到	

                case OID_code_em.Wait_until: path += "54"; break;    // 等待直到	

                case OID_code_em.C_18308: path += "55"; break;   //	检测到障碍物
                case OID_code_em.C_18309: path += "56"; break;   //	检测不到障碍物

                case OID_code_em.Wait_time: path += "62"; break;     //	等待时间

                //                case OID_code_em.C_18311: path += "null"; break;   //	
                //                case OID_code_em.C_18312: path += "null"; break;   //	
                //                case OID_code_em.C_18313: path += "null"; break;   //	
                //                case OID_code_em.C_18314: path += "null"; break;   //	

                //                case OID_code_em.C_18401: path += "null"; break;   //	
                //                case OID_code_em.C_18402: path += "null"; break;   //	

                case OID_code_em.LED_on: path += "26"; break;    //	亮灯
                case OID_code_em.LED_red: path += "20"; break;   //	亮红色
                case OID_code_em.LED_green: path += "21"; break;     //	亮绿色
                case OID_code_em.LED_blue: path += "22"; break;  //	亮蓝色
                case OID_code_em.LED_yellow: path += "23"; break;    //	亮黄色
                case OID_code_em.LED_cyan: path += "24"; break;  //	亮青色
                case OID_code_em.LED_orange: path += "25"; break;    //	亮橙色
                case OID_code_em.LED_purple: path += "26"; break;    //	亮紫色
                case OID_code_em.LED_off: path += "27"; break;   //	关灯

                //                case OID_code_em.C_18412: path += "null"; break;   //	
                //                case OID_code_em.C_18413: path += "null"; break;   //	

                //               case OID_code_em.Piano_1: path += "null"; break;   //	钢琴1
                //               case OID_code_em.Piano_2: path += "null"; break;   //	钢琴2
                //               case OID_code_em.Piano_3: path += "null"; break;   //	钢琴3
                //               case OID_code_em.Piano_4: path += "null"; break;   //	钢琴4
                //               case OID_code_em.Piano_5: path += "null"; break;   //	钢琴5
                //               case OID_code_em.Piano_6: path += "null"; break;   //	钢琴6
                //               case OID_code_em.Piano_7: path += "null"; break;  //	钢琴7

                case OID_code_em.Voice_hi: path += "28"; break;     //	播报你好
                case OID_code_em.Voice_welcome: path += "29"; break;    //	播报欢迎
                case OID_code_em.Voice_thanks: path += "30"; break;     //	播报谢谢
                case OID_code_em.Voice_care: path += "31"; break;   //	播报请
                case OID_code_em.Voice_bye: path += "32"; break;    //	播报再见
                case OID_code_em.Voice_duck: path += "34"; break;   //	播报鸭子叫
                case OID_code_em.Voice_bird: path += "35"; break;   //	播报鸟叫
                case OID_code_em.Voice_horse: path += "36"; break;  //	播报马叫
                case OID_code_em.Voice_sheep: path += "37"; break;  //	播报羊叫
                case OID_code_em.Voice_cat: path += "38"; break;    //	播报猫叫
                case OID_code_em.Voice_dog: path += "39"; break;    //	播报狗叫
                case OID_code_em.Voice_cow: path += "40"; break;    //	播报牛叫
                case OID_code_em.Voice_dinosaur: path += "41"; break;   //	播报恐龙叫
                case OID_code_em.Voice_chicken: path += "42"; break;    //	播报鸡叫
                case OID_code_em.Voice_plane: path += "43"; break;  //	播报飞机声
                case OID_code_em.Voice_helicopter: path += "44"; break;     //	播报螺旋桨声
                case OID_code_em.Voice_didi: path += "45"; break;   //	播报汽车鸣笛
                case OID_code_em.Voice_car: path += "47"; break;    //	播报汽车启动
                case OID_code_em.Voice_tank: path += "46"; break;   //	播报坦克声
                case OID_code_em.Voice_gunfire: path += "null"; break;    //	播报坦克开炮
                case OID_code_em.Voice_heart: path += "null"; break;  //	播报心跳声
                case OID_code_em.Voice_haha: path += "null"; break;   //	播报哈哈
                case OID_code_em.Voice_wow: path += "null"; break;    //	播报哇哦
                case OID_code_em.Voice_whistle: path += "33"; break;    //	播报吹口哨

                // pubbo扩展
                case OID_code_em.Head_up: path += "18"; break;  //	抬头
                case OID_code_em.Head_dw: path += "19"; break;  //	低头

                case OID_code_em.While_obstacle: path += "58"; break;   //	循环直到有障碍
                case OID_code_em.While_no_obstacle: path += "59"; break;    //	循环直到无障碍
                case OID_code_em.Wait_obstacle: path += "60"; break;    //	等待直到有障碍
                case OID_code_em.Wait_no_obstacle: path += "61"; break;     //	等待直到无障碍

                case OID_code_em.Voice_110: path += "48"; break;    //	警车声
                case OID_code_em.Voice_120: path += "49"; break;    //	救护车声
                case OID_code_em.Voice_119: path += "50"; break;    //	消防车声
                case OID_code_em.Turn_around: path += "8"; break;    //	掉头

                default: path += "null"; break;
            }

            path += ".png";

            System.Drawing.Image image = System.Drawing.Image.FromFile(path);

            return image;
        }
    }
}
