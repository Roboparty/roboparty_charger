#ifndef __Com_B_Server_H__
#define __Com_B_Server_H__

#include "stdint.h"
#include "Com_B_io_U1.h"
#include "Com_B_Fifo_U1.h"

#define My_Role				Role_Robot_Master
#define My_HardInfo			"Pubbo"

#define Com_B_U1_read_len	(Com_B_Fifo_U1_Size)


/* 错误类型定义 */
typedef enum
{
	RES_Ok					= 0x00,	// 通信成功
	RES_No_Begin			= 0x01,	// 通信失败，检测不到帧头
	RES_Crc_Err				= 0x02,	// 通信失败，CRC校验失败
	RES_Data_Err			= 0x03,	// 通信失败，数据有误
	RES_IO_Err				= 0x04,	// IO操作错误
	RES_no_permission		= 0x05,	// 没有权限

	RES_short_length		= 0xf0,	// 本帧长度不够

	RES_default				= 0xff,	// 本帧不需要回复
} Com_B_RES_em;

/* 角色定义 */
typedef enum
{
	Role_None				= 0x00,	// 未定义

	Role_Robot_Master		= 0x01,	// 机器人主机

	Role_PC_USB				= 0x09,	// 电脑
	
	Role_broadcast			= 0x0F,	// 广播
} Com_B_Role_em;

/* 帧类型定义 */
typedef enum
{
	/* ACK */
	CMD_NAK					= 0x00AB,	// 通用no应答指令
	CMD_ACK					= 0x00AC,	// 通用应答指令
	CMD_BT_STA				= 0x00BE,	// 蓝牙状态帧

	/* DevInfo */
	CMD_AskDevInfo			= 0x0000,	// 询问设备信息
	CMD_RspAskDevInfo		= 0x8000,	// 回复设备信息帧

	/* Sta */
	CMD_AskSta				= 0x0001,	// 询问状态帧
	CMD_RspAskSta			= 0x8001,	// 回复状态帧

	/* OTA */
	CMD_OTA_Begin			= 0x00A0,	// 蓝牙设备发出的OTA 开始，128
	CMD_OTA_data			= 0x00A1,	// 蓝牙设备发出的OTA ing
	CMD_OTA_End				= 0x00A2,	// 蓝牙设备发出的OTA 结束

	/* Upgrade */
	CMD_Upgrade_Begin		= 0x00B0,	// 机器人主机升级 开始，1024
	CMD_Upgrade_data		= 0x00B1,	// 机器人主机升级 ing
	CMD_Upgrade_End			= 0x00B2,	// 机器人主机升级 结束

	/* Voice_Upgrade */
	CMD_Voice_Upgrade_Begin		= 0x00C0,	// 语音芯片Upgrade 开始，1024
	CMD_Voice_Upgrade_data		= 0x00C1,	// 语音芯片Upgrade ing
	CMD_Voice_Upgrade_End		= 0x00C2,	// 语音芯片Upgrade 结束

	/* Voice_OTA */
	CMD_Voice_OTA_Begin			= 0x00CA,	// 语音芯片OTA 开始，128
	CMD_Voice_OTA_data			= 0x00CB,	// 语音芯片OTA ing
	CMD_Voice_OTA_End			= 0x00CC,	// 语音芯片OTA 结束

	/* BT_Prog */
	CMD_BT_Prog					= 0xBE00,	// 蓝牙遥控编程

	/* text */
	CMD_text					= 0x00F7,	// 文本指令

} Com_B_CMD_em;

/* 单帧通信 结构体 */
typedef struct
{
	/* 接收缓存 */
	char read_U1_data[Com_B_U1_read_len];
	uint16_t read_U1_n;

	/* 数据包 */
	uint16_t		Len;		// 数据包长度，从包头到校验的字节长度
	Com_B_Role_em	Role_TX;	// 发送方
	Com_B_Role_em	Role_RX;	// 接收方
	Com_B_CMD_em	CMD;		// 命令字
	uint16_t		CRC_RX;		// 收到的校验码
	uint16_t		CRC_calcu;	// 计算出的校验码

	/* ACK次数 */
	uint32_t ACK_count_Robot;
	uint32_t ACK_count_PC_USB;
	uint32_t ACK_count_broadcast;

	uint32_t NAK_count_Robot;
	uint32_t NAK_count_PC_USB;
	uint32_t NAK_count_broadcast;

	uint32_t 		time_last;
	uint32_t        rx_count;
	uint32_t        tx_count;

	uint8_t 		*debug;
} Com_B_pack_t;

/* 文件传输 结构体 */
typedef struct
{
	// Begin
	uint8_t  Name[32];
	uint32_t Size;
	uint16_t Crc;

	// data
	uint32_t pack_num_need;
	uint32_t pack_num;
	uint32_t Addr;
	uint32_t offset;
	uint8_t  *buff;
	uint32_t pick_size;

	// end

	// other


	uint32_t HasRec;
} Com_B_Upgrade_t;

extern Com_B_pack_t    Com_B_pack;
extern Com_B_Upgrade_t Com_B_Upgrade;
extern Com_B_Upgrade_t Com_B_OTA;

void Com_B_Init(void);//初始化
void Com_B_U1_Server (void);
void Com_B_U4_Server (void);
void Com_B_BLE_Server (void);

void Com_B_send_pack (Com_B_Role_em Role_TX, Com_B_Role_em Role_RX, Com_B_CMD_em CMD, const uint8_t *data, uint16_t len);
void Com_B_send_ACK(Com_B_Role_em Role_TX, Com_B_Role_em Role_RX, Com_B_CMD_em CMD, uint16_t num, uint16_t crc);
void Com_B_send_NACK(Com_B_Role_em Role_TX, Com_B_Role_em Role_RX, Com_B_CMD_em CMD, Com_B_RES_em res, uint16_t num, uint16_t crc);

int  Com_B_send_pack_wait_ack (Com_B_Role_em Role_TX, Com_B_Role_em Role_RX, Com_B_CMD_em CMD, const uint8_t *data, uint16_t data_len, uint16_t time_interval, uint16_t time_out);

uint8_t *Com_B_FindPackBegin(uint8_t *data, uint16_t len);
Com_B_RES_em Com_B_Analyze(uint8_t *rec_data, uint16_t len, uint16_t *len_useful);

uint32_t Com_B_Read_ACK_count (Com_B_Role_em Role);
uint32_t Com_B_Read_NAK_count (Com_B_Role_em Role);

void Com_B_test(void);

#endif














