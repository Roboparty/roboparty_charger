/**********************************************************************************
*
**********************************************************************************/
#ifndef __Reset_RAM_H__
#define __Reset_RAM_H__

#include "stdint.h"

#define Reset_RAM_ADDR	(0x20000000 + 19*1024)	//从第19K位置放置RAM标志位

#define Reset_RAM_HEAD	0xaaaa5555

/* 上一次复位类型定义 */
typedef enum
{
	next_boot_default 		= 0x00,	// 默认方式，倒计时3秒启动
	next_boot_fast 			= 0x01,	// 快速启动
	next_boot_Upgrade 		= 0x02,	// 启动到系统升级
	next_boot_key_ON 		= 0x03,	// 使用按键开机
	next_bootloader 		= 0x04,	// bootloader

} next_boot_em;

#define voice_cfg_hello			0x01	// BIT0
#define voice_cfg_bt_connect	0x02	// BIT1

/* 参数数据结构体 */
typedef struct
{
	uint32_t HEAD;				// 固定头0xaaaaaaaa

	next_boot_em 	next_boot;	// 下一次启动方式
	uint8_t 		voice_cfg;	// 启动后声音播报选项
} Reset_RAM_t;

extern Reset_RAM_t *Reset_RAM;

uint8_t Reset_RAM_check (void);
void Reset_RAM_disable (void);
void Reset_RAM_set (next_boot_em next_boot, uint8_t voice_hello, uint8_t voice_bt_connect);

#endif

