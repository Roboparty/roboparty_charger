using OpenCL.Net;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace 移动机器人上位机
{
    class Filter
    {

        public static int Filter_Avg_Int(int[] p, int len)
        {
            if (p == null || p.Length < len || len <= 0)
                throw new ArgumentException("输入数组长度不足或参数无效");

            int sum = 0;
            for (int i = 0; i < len; i++)
            {
                sum += p[i];
            }
            return sum / len;
        }

        public static int Filter_Int_5(int[] p)
        {
            if (p == null || p.Length < 5)
                throw new ArgumentException("输入数组长度必须至少为10");

            int[] databuffer = new int[5];
            Array.Copy(p, databuffer, 5);

            // 冒泡排序
            for (int j = 0; j < 4; j++)
            {
                for (int i = 0; i < 4 - j; i++)
                {
                    if (databuffer[i] > databuffer[i + 1])
                    {
                        int temp = databuffer[i];
                        databuffer[i] = databuffer[i + 1];
                        databuffer[i + 1] = temp;
                    }
                }
            }

            // 取中间值
            int result = databuffer[2];
            return result;
        }

        public static int Filter_Int_10(int[] p)
        {
            if (p == null || p.Length < 10)
                throw new ArgumentException("输入数组长度必须至少为10");

            int[] databuffer = new int[10];
            Array.Copy(p, databuffer, 10);

            // 冒泡排序
            for (int j = 0; j < 9; j++)
            {
                for (int i = 0; i < 9 - j; i++)
                {
                    if (databuffer[i] > databuffer[i + 1])
                    {
                        int temp = databuffer[i];
                        databuffer[i] = databuffer[i + 1];
                        databuffer[i + 1] = temp;
                    }
                }
            }

            // 取中间456次的平均值
            int result = (databuffer[4] + databuffer[5] + databuffer[6]) / 3;
            return result;
        }
    }
}
