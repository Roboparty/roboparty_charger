/***********************************************************************
* 驱动
*
* 作者：星希望532（xxing532）
* 日期：2024年4月29日
***********************************************************************/
#include "Com_B_Server.h"
#include "COM_B_fun.h"
#include "Com_B_Send_fun.h"
#include "Com_B_io_U1.h"
#include "CRC16_Modbus.h"
#include "string.h"
#include "stdio.h"
#include "timer.h"
#include "delay.h"
#include "PagManage.h"


Com_B_pack_t    Com_B_pack;
Com_B_Upgrade_t Com_B_Upgrade;

/***********************************************************************
* 初始化
***********************************************************************/
void Com_B_Init(void)
{
	Com_B_Fifo_U1_Init (&Com_B_Fifo_U1);
	
	memset(&Com_B_pack,    0, sizeof Com_B_pack);
	memset(&Com_B_Upgrade, 0, sizeof Com_B_Upgrade);

	Com_B_pack.debug = "";
}

/***********************************************************************
*
***********************************************************************/
void Com_B_U1_Server(void)
{
	// 从fifo中读取数据，遇到帧尾则解析
	uint8_t res;
	uint8_t byte;
	uint16_t len_useful;

	do
	{
		res = Com_B_Fifo_U1_Out (&Com_B_Fifo_U1, &byte);
		if (res == Com_B_Fifo_U1_OperateOk)
		{
			Com_B_pack.debug = "Com_B_Fifo_U1_OperateOk";
			Com_B_pack.read_U1_data[Com_B_pack.read_U1_n] = byte;
			Com_B_pack.read_U1_n++;
			if (Com_B_pack.read_U1_n >= Com_B_U1_read_len) // 超出，丢弃帧
			{
				Com_B_pack.debug = ">= Com_B_U1_read_len";
				memset ((void*) Com_B_pack.read_U1_data, 0, Com_B_U1_read_len);
				Com_B_pack.read_U1_n = 0;
			}
		}
	} while (res == Com_B_Fifo_U1_OperateOk);
	// 此处可以清fifo

	if( Com_B_U1_rev_ok && Com_B_pack.read_U1_n>=10)	// 满足一帧条件
	{
		Com_B_U1_rev_ok = 0;
		Com_B_pack.debug = "Com_B_U1_rev_ok";

		// 解析出数据包内容
		Com_B_RES_em Res;

		/* 寻找 开始标志 与 结束标志 */
		char *begin;
		do
		{
			Com_B_pack.debug = "FindBegin";
			begin = Com_B_FindPackBegin(Com_B_pack.read_U1_data, Com_B_pack.read_U1_n);
			if( begin )	// 找到 开始标志 与 结束标志
			{
				Com_B_pack.debug = "Com_B_U1_Analyze";
				Res = Com_B_Analyze (begin, Com_B_pack.read_U1_n, &len_useful);
				if( Res == RES_short_length )					// 长度不够
				{
					//Com_B_timer_start();
					Com_B_pack.debug = "RES_short_length";
					return;
				}
				else											// 解析成功
				{
					// 销毁帧
					if (len_useful < 2 )
					{
						len_useful = 2;
					}
					else
					{
						uint16_t len_max = Com_B_U1_read_len - (begin-Com_B_pack.read_U1_data);
						if(len_useful > len_max )
						{
							len_useful = len_max;
						}
						else
						{
						}
					}
					memset(begin, 0, len_useful);// 销毁帧
				}
			}
		}while(begin);

		Com_B_pack.debug = "memset Com_B_pack";
		memset ((void*) Com_B_pack.read_U1_data, 0, Com_B_U1_read_len);
		Com_B_pack.read_U1_n = 0;
	}
}

/***********************************************************************
* 发送操作
***********************************************************************/
static uint8_t  Send_arr[256];
static uint16_t Send_arr_n = 0;

static void Send_clean(void)
{
	memset(Send_arr, 0, sizeof Send_arr);
	Send_arr_n = 0;
}

static void Send_add(uint8_t byte)
{
	Send_arr[Send_arr_n] = byte;
	Send_arr_n++;
}

/***********************************************************************
 * 发送一帧
 * Role_RX  接收方
 * CMD      命令字
 * data[]   数据
 * data_len 有效数据长度
 ***********************************************************************/
void Com_B_send_pack(Com_B_Role_em Role_TX, Com_B_Role_em Role_RX, Com_B_CMD_em CMD, const uint8_t *data, uint16_t data_len)
{
	/* 清空缓存区 */
	Send_clean();

	/* 帧头 */
	Send_add(0xAE);
	Send_add(0xB0);

	/* LEN */
	uint16_t len = data_len + 10;
	Send_add(len>>8);
	Send_add(len);

	/* 报文方向 */
	Send_add(Role_TX);
	Send_add(Role_RX);

	/* 命令字 */
	Send_add(CMD>>8);
	Send_add(CMD);

	/* 数据 */
	uint16_t i;
	for(i=0; i<data_len; i++)
	{
		Send_add(data[i]);
	}

	/* 校验 */
	uint16_t CRC_calcu = CRC16_Modbus (Send_arr, Send_arr_n);
	Send_add(CRC_calcu>>8);
	Send_add(CRC_calcu);

	/* 发送 */
	Com_B_send_n_byte(Role_RX, Send_arr, Send_arr_n);
}

/***********************************************************************
 * 发送ACK帧
 ***********************************************************************/
void Com_B_send_ACK(Com_B_Role_em Role_TX, Com_B_Role_em Role_RX, Com_B_CMD_em CMD, uint16_t num, uint16_t crc)
{
	uint8_t data[5];

	/* 回复的帧类型 */
	data[0] = CMD>>8;
	data[1] = CMD;

	/* 升级帧编号 */
	data[2] = num>>8;
	data[3] = num;

	/* 发送 */
	Com_B_send_pack (Role_TX, Role_RX, CMD_ACK, data, 4);
}

/***********************************************************************
 * 发送NACK帧
 ***********************************************************************/
void Com_B_send_NACK(Com_B_Role_em Role_TX, Com_B_Role_em Role_RX, Com_B_CMD_em CMD, Com_B_RES_em res, uint16_t num, uint16_t crc)
{
	uint8_t data[7];

	/* 回复的帧类型 */
	data[0] = CMD>>8;
	data[1] = CMD;

	/* 错误类型 */
	data[2] = res;

	/* 升级帧编号 */
	data[3] = num>>8;
	data[4] = num;

	/* crc */
	data[5] = Com_B_pack.CRC_calcu>>8;
	data[6] = Com_B_pack.CRC_calcu;

	/* 发送 */
	Com_B_send_pack (Role_TX, Role_RX, CMD_NAK, data, 7);
}

/***********************************************************************************
 * 发送数据帧 and 等待ACK
 * 参数：
 * 返回：0成功；-1超时；-2错误太多
 ***********************************************************************************/
int Com_B_send_pack_wait_ack(Com_B_Role_em Role_TX, Com_B_Role_em Role_RX,
							 Com_B_CMD_em CMD,
							 const uint8_t *data, uint16_t data_len,
							 uint16_t time_interval, uint16_t time_out)
{
	uint8_t Err_count = 0;
	uint16_t times = 0;
	uint8_t ACK_count;
	uint8_t NACK_count;

Begin:
	/* 发送数据帧 */
	Com_B_send_pack(Role_TX, Role_RX, CMD, data, data_len);

	ACK_count  = Com_B_Read_ACK_count (Role_RX);
	NACK_count = Com_B_Read_NAK_count (Role_RX);

	/* 等待ACK */
	while(1)
	{
		times++;

		if (ACK_count != Com_B_Read_ACK_count (Role_RX))    // 发送成功，退出
		{
			goto End;
		}

		if (NACK_count != Com_B_Read_NAK_count (Role_RX))    // 发送失败，重试
		{
			Err_count++;

			if (Err_count > 10)                         // 错误太多
			{
				return -2;
			}

			goto Begin;
		}

		if (times % time_interval == time_interval-1)                      // 一段时间无响应，重试
		{
			goto Begin;
		}

		if (times > time_out)                           // 超时，退出
		{
			return -1;
		}

		/* 间隔 */
		delay_ms(1);
	}

End:
	return 0;
}

/**********************************************************************
* 寻找 开始标志
**********************************************************************/
uint8_t *Com_B_FindPackBegin(uint8_t *data, uint16_t len)
{
	uint16_t i;

	len = len - 1;

	for(i=0; i<len; i++)
	{
		if( data[i]==0xae && data[i+1]==0xb0 )
		{
			return data+i;
		}
	}
	return 0;
}

/**********************************************************************
* 解析数据
**********************************************************************/
Com_B_RES_em Com_B_Analyze(uint8_t *begin, uint16_t len, uint16_t *len_useful)
{
	#define Com_B_DATA 	(begin+8)
	#define Com_B_LEN 	(Com_B_pack.Len-10)

	uint8_t i;
	Com_B_RES_em res = RES_Ok;

	/* 长度 */
	Com_B_pack.Len = begin[2]<<8 | begin[3];

	/* 长度是否合法 */
	if( len < Com_B_pack.Len )
	{
		Com_B_pack.debug = "short_length";
		return RES_short_length;
	}

	if( Com_B_pack.Len < 9 )	// 数据包错误
	{
		Com_B_pack.debug = "Com_B_pack.Len < 9";
		return RES_Data_Err;
	}

	if( Com_B_pack.Len > len )	// 数据包错误
	{
		Com_B_pack.debug = "Com_B_pack.Len > len";
		return RES_Data_Err;
	}

	if( Com_B_pack.Len > 2000 )	// 数据包错误
	{
		Com_B_pack.debug = "Com_B_pack.Len > 2000";
		return RES_Data_Err;
	}

	/* 报文方向 */
	Com_B_pack.Role_TX = begin[4];
	Com_B_pack.Role_RX = begin[5];

	/* CMD */
	Com_B_pack.CMD = begin[6]<<8 | begin[7];

	/* 校验 */
	Com_B_pack.CRC_RX    = begin[Com_B_pack.Len-2]<<8 | begin[Com_B_pack.Len-1];	Com_B_pack.debug = "CRC_RX";
	Com_B_pack.CRC_calcu = CRC16_Modbus (begin, Com_B_pack.Len-2);					Com_B_pack.debug = "CRC_calcu";

	if (Com_B_pack.CRC_calcu != Com_B_pack.CRC_RX)	// 校验 不正确
	{
		//printf("Com_B CRC Err, %d != %d\r\n", Com_B_pack.CRC_RX, Com_B_pack.CRC_calcu);
		/* 发送NACK */
		Com_B_send_NACK(My_Role, Com_B_pack.Role_TX, Com_B_pack.CMD, RES_Crc_Err, 0, Com_B_pack.CRC_calcu);
		return RES_Crc_Err;
	}

	*len_useful = Com_B_pack.Len;

	/* 预处理：标记设备在线 */
	switch( Com_B_pack.Role_TX )
	{
		case Role_Robot_Master	: 	break;
		case Role_PC_USB		: 	break;
		case Role_broadcast		: 	break;

		default:  break;
	}

	/* 处理 */
	if (Com_B_pack.Role_RX != My_Role && Com_B_pack.Role_RX!=Role_broadcast)	// 不是我的，转发之
	{
		Com_B_send_pack (Com_B_pack.Role_TX, Com_B_pack.Role_RX, Com_B_pack.CMD, Com_B_DATA, Com_B_LEN);
	}
	else if( Com_B_pack.Role_RX==My_Role || Com_B_pack.Role_RX==Role_broadcast )// 是我的，执行之
	{
		Com_B_pack.debug = "Role_RX==My_Role";
		switch (Com_B_pack.CMD)
		{
			case CMD_NAK:				res = CMD_Fun_NACK (Com_B_pack.Role_TX, Com_B_DATA, Com_B_LEN);				break;
			case CMD_ACK:				res = CMD_Fun_ACK (Com_B_pack.Role_TX, Com_B_DATA, Com_B_LEN);				break;

//			case CMD_AskDevInfo:		res = CMD_Fun_AskDevInfo (Com_B_pack.Role_TX, Com_B_DATA, Com_B_LEN);			break;
			case CMD_RspAskDevInfo:		res = CMD_Fun_RspAskDevInfo (Com_B_pack.Role_TX, Com_B_DATA, Com_B_LEN);			break;

//			case CMD_AskSta:			res = CMD_Fun_AskSta (Com_B_pack.Role_TX, Com_B_DATA, Com_B_LEN);		break;
//			case CMD_RspAskSta:			res = CMD_Fun_RspAskSta (Com_B_pack.Role_TX, Com_B_DATA, Com_B_LEN);		break;

			case CMD_Upgrade_Begin:		res = CMD_Fun_Upgrade_Begin (Com_B_pack.Role_TX, Com_B_DATA, Com_B_LEN);	break;
			case CMD_Upgrade_data:		res = CMD_Fun_Upgrade_data (Com_B_pack.Role_TX, Com_B_DATA, Com_B_LEN);	break;
			case CMD_Upgrade_End:		res = CMD_Fun_Upgrade_End (Com_B_pack.Role_TX, Com_B_DATA, Com_B_LEN);		break;

//			case CMD_OTA_Begin:			res = CMD_Fun_OTA_Begin (Com_B_pack.Role_TX, Com_B_DATA, Com_B_LEN);		break;
//			case CMD_OTA_data:			res = CMD_Fun_OTA_data (Com_B_pack.Role_TX, Com_B_DATA, Com_B_LEN);		break;
//			case CMD_OTA_End:			res = CMD_Fun_OTA_End (Com_B_pack.Role_TX, Com_B_DATA, Com_B_LEN);			break;

			case CMD_text:				res = CMD_Fun_text (Com_B_pack.Role_TX, Com_B_DATA, Com_B_LEN);				break;

			default: 					res = RES_default;	//printf("Unknow Pack 0x%02x\r\n", Com_B_pack.CMD);
				break;
		}

		Com_B_pack.debug = "CMD_end";

		/* 回复 */
		if( res == RES_default )	// 不回复
		{

		}
		else if( res == RES_Ok )	// 回复ACK
		{
			Com_B_send_ACK(My_Role, Com_B_pack.Role_TX, Com_B_pack.CMD, 0, Com_B_pack.CRC_calcu);
		}
		else						// 回复NACK
		{
			Com_B_send_NACK(My_Role, Com_B_pack.Role_TX, Com_B_pack.CMD, res, 0, Com_B_pack.CRC_calcu);
		}
	}

	/* 帧统计 */
	Com_B_pack.rx_count++;
	Com_B_pack.time_last = GetTime_100ms ();	// 上一次接收时间，用于判断掉线

	return RES_Ok;
}

uint32_t Com_B_Read_ACK_count (Com_B_Role_em Role)
{
	uint32_t res;
	switch( Role )
	{
		case Role_Robot_Master	: res = Com_B_pack.ACK_count_Robot;			break;
		case Role_PC_USB		: res = Com_B_pack.ACK_count_PC_USB;		break;
		case Role_broadcast		: res = Com_B_pack.ACK_count_broadcast;		break;

		default:  break;
	}

	return res;
}

uint32_t Com_B_Read_NAK_count (Com_B_Role_em Role)
{
	uint32_t res;
	switch( Role )
	{
		case Role_Robot_Master	: res = Com_B_pack.NAK_count_Robot;			break;
		case Role_PC_USB		: res = Com_B_pack.NAK_count_PC_USB;		break;
		case Role_broadcast		: res = Com_B_pack.NAK_count_broadcast;		break;

		default:  break;
	}

	return res;
}


