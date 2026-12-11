/**********************************************************************************
* 通信服务
*	
*	负责与 zigbee 上位机通信，包括数据包的解析，回应，通信中断的检测等
* 作者：星希望（）
* 日期：2016年3月19日
**********************************************************************************/
#include <Com_io.h>
#include "usart.h"
#include "Com_Server.h"
#include "Com_CMD_fun.h"
#include "Com_Fifo.h"
#include "string.h"
#include "stdio.h"


Com_Server_t Com_Server_data;


/**********************************************************************************
* 通信服务初始化
**********************************************************************************/
void Com_Init(void)
{
	Com_FIFO_Init(&Com_Fifo);
	
	memset(&Com_Server_data, 0, sizeof Com_Server_data);
	Com_Server_data.enable = 1;
	Com_Server_data.Cmd_count   = Com_CMD_get_count();
	Com_Server_data.ECHO_enable = 1;
	
	Com_Server_EXIT();// 准备下一次运行
}

/**********************************************************************************
* 通信 服务函数
**********************************************************************************/
void Com_Server(void)
{
	if( Com_Server_data.enable )
	{
		uint8_t res;
		res = Com_Server_data.ProgramRun( Com_Server_data.read_data );
		if( res == 0 )
		{
			Com_Server_EXIT();
		}
		else
		{

		}
	}
}

void Com_Server_EXIT(void)
{
	// 清空零时缓冲区
	memset((void*)Com_Server_data.read_data, 0, Com_read_len);
	Com_Server_data.read_n = 0;
	
	// 准备下一次运行
	Com_Server_data.ProgramRun = Com_Server_Seach;
	Debug_SendString("Boot: ");	// 准备下一次运行
}

uint8_t Com_Server_Seach(const char *dat)
{
	//零时缓冲区
	uint8_t res, temp;
	
	// 从fifo中读取数据，遇到帧尾则解析
	do{
		res = Com_FIFO_Out(&Com_Fifo, &temp);
		if( res == Com_FIFO_OperateOk )
		{
			Com_Server_data.read_data[Com_Server_data.read_n] = temp;
			Com_Server_data.read_n++;
			if( Com_Server_data.read_n>=Com_read_len )// 超出，丢弃帧
			{
				memset((void*)Com_Server_data.read_data, 0, Com_read_len);
				Com_Server_data.read_n = 0;
			}
			
			/* ECHO */
			if( Com_Server_data.ECHO_enable )
			{
				if(temp == '\r')
				{
					Debug_SendString("\r\n");
				}
				else
				{
					uint8_t str[2] = {0,0};
					str[0] = temp;
					Debug_SendString(str);
				}
			}

			// 检测到回车
			if( temp=='\r' )
			{
				if( Com_Server_data.read_data[0] != '\r' )
				{
					// 解析出数据包内容
					Com_Analyze_Package(Com_Server_data.read_data);
				}
				else
				{
					Com_Server_EXIT();
				}
			}
		}
	}while(res == Com_FIFO_OperateOk);
	
//	Com_busy = 0;
	
	return 1;
}

/**********************************************************************
* 解析出数据包内容
* 星希望（待完善）
**********************************************************************/
void Com_Analyze_Package(const char *rec_data)
{
	uint16_t i;
	char *find;
	
	/* 查找命令表 */
	for(i=0; i<Com_Server_data.Cmd_count; i++)					//遍历命令表
	{
		find = strstr( rec_data, Com_CMD_list[i].CMD);
		if( find ) // 该指令存在
		{
			Com_Server_data.ProgramRun = Com_CMD_list[i].Program;// 权限交给对应函数
			return;
		}
	}
	// 在上述循环中没有找到匹配的命令
	//printf("%s", rec_data);
	Debug_SendString(" CMD not found\r\n");
}


