/**********************************************************************************
* 控制参数存储器
* 此文件必须保持 BootLoader 与 APP 一致
**********************************************************************************/ 	
#ifndef __Boot_Config_H__
#define __Boot_Config_H__

#include "stdint.h"
#include "stmflash.h"

/* 参数数据结构体 */
typedef struct
{
	char SoftwareDate[14];// 软件版本号

	uint32_t Version;			// 参数已写入过，区分与第一次刷机后所有参数一片空白
	uint16_t Size;				// 参数大小，当参数大小发生变化是，将恢复出厂设置
	uint32_t Write_Count;		// 写入次数

	uint8_t Bootloader_permission;// 是否允许刷写bootloader

	uint16_t end;			// 因flash是16bit对齐，放置变量，防止下标越界

}Boot_Cfg_t;

extern Boot_Cfg_t Boot_Cfg;

void Boot_Cfg_init(void);
uint8_t Boot_Cfg_default(void);
void Boot_Cfg_Print(void);
void Boot_Cfg_Read(void);
void Boot_Cfg_Write(void);


#endif

