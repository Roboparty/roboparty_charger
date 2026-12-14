/***********************************************************************
* 程序说明：固件状态管理，用 App_sta_t（Size/OK/CRC）记录 APP1、备份区 APP2 与 PicoC 三段 Flash 状态。
* 调用示例：
*     App_sta_init();       // 读取三段固件状态
*     App1_sta.OK = 1; App1_sta.Size = size; App1_sta.crc = crc;
*     App1_sta_Write();     // 更新 APP1 状态
*
* 作者：星希望532（xxing532）
* 日期：2024年4月29日
***********************************************************************/
#include "App_sta.h"
#include "Iap_Upgrade.h"
#include "Reset_RAM.h"
#include "main.h"
#include "stmflash.h"
#include <stdio.h>
#include <string.h>

/***********************************************************************
* 初始化
***********************************************************************/
void App_sta_init (void)
{
	App1_sta_Read ();
	App_sta_Print ();
}

/***********************************************************************
* 打印
***********************************************************************/
void App_sta_Print (void)
{
	Debug_SendString("/**** App_sta ****/\r\n");

	Debug_SendString("APP1\r\n");
	Debug_SendString("  Addr    :   0x"); 	Debug_SendHex(8, FLASH_APP1_ADDR); Debug_SendString("\r\n");
	Debug_SendString("  Size    :   "); 	Debug_SendDec(App1_sta.Size); 	Debug_SendString("/"); Debug_SendDec(APP1_Size); Debug_SendString(" Byte\r\n");
	Debug_SendString("  OK      :   "); 	Debug_SendDec(App1_sta.OK); 	Debug_SendString("\r\n");
	Debug_SendString("  CRC     :   0x"); 	Debug_SendHex(4, App1_sta.crc); Debug_SendString("\r\n");
	Debug_SendString("\r\n");
}

/************************************************* App1 *********************************************/
App_sta_t App1_sta;

/***********************************************************************
* 读取
***********************************************************************/
void App1_sta_Read(void)
{
	STMFLASH_Read (FLASH_APP1_sta_ADDR, (u16*)&App1_sta, sizeof(App1_sta)/2 );
}

/***********************************************************************
* 写入
***********************************************************************/
void App1_sta_Write(void)
{
	STMFLASH_Write(FLASH_APP1_sta_ADDR, (u16*)&App1_sta, sizeof(App1_sta)/2 );
}

