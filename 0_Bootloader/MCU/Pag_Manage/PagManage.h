#ifndef __PagManage_H__
#define __PagManage_H__

#include "Boot_Config.h"

#include "string.h"
#include "stdio.h"
#include "stdint.h"
#include "stdlib.h"

#include "usart.h"
#include "timer.h"
#include "key.h"
#include "oled.h"

#include "Iap_Upgrade.h"
#include "Com_B_Server.h"
#include "CRC16_Modbus.h"
#include "Reset_RAM.h"

/* 结构体 */
typedef struct
{
	/* 页面管理 */
	void (*Pag_run)(void);
	uint8_t Form_Load;			// 加载页面时置1
	uint8_t Data_Refresh;		// 刷新页面时置1
	uint8_t Form_UnLoad;		// 关闭页面时置1

	/* 定时逻辑 */
	uint32_t time_refresh;		// 定时刷新逻辑
	uint32_t time_jump;			// 定时跳转逻辑
}PagManage_t;

extern PagManage_t PagMge;

void PagManage(void);
void Pag_load   ( void (*Pag_fun)(void) );
void Pag_cutover( void (*Pag_fun)(void) );

uint8_t if_Form_Load(void);
uint8_t if_Data_Refresh(void);
uint8_t if_Form_UnLoad(void);



/* Pags */
void Pag_boot_timer_down (void);
void Pag_desktop (void);
void Pag_download_PC (void);
void Pag_OTA_Upgrade (void);
void Pag_load_app (void);

void Pag_PWER_ON (void);

void Pag_info_Success (void);
void Pag_info_Fail (void);

#endif

