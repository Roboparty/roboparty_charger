#ifndef __App_sta_H__
#define __App_sta_H__

#include "stdint.h"

/* 参数数据结构体 */
typedef struct
{
	uint32_t Size;		//
	uint8_t  OK;		//
	uint16_t crc;		//
} App_sta_t;

void App_sta_init (void);
void App_sta_Print (void);

/************************************************* App1 *********************************************/
extern App_sta_t App1_sta;

void App1_sta_Read(void);
void App1_sta_Write(void);

/************************************************* App2 *********************************************/
extern App_sta_t App2_sta;

void App2_sta_Read(void);
void App2_sta_Write(void);

/************************************************* PicoC *********************************************/
extern App_sta_t PicoC_sta;

void PicoC_sta_Read(void);
void PicoC_sta_Write(void);

#endif














