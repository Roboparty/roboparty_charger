
#ifndef __Com_Server_H__
#define __Com_Server_H__	 

#include "stdint.h"
#include <Com_io.h>

#define 	Com_read_len		64

/**********************************************
* 串口控制台 结构体
**********************************************/
typedef struct 	//共32字节
{
	uint8_t   enable;
	uint8_t   ECHO_enable;
	char read_data[Com_read_len];
	uint8_t   read_n;

	uint16_t  Cmd_count;
	uint8_t  (*ProgramRun)(const char *);			// 正在运行的子函数
}Com_Server_t;


extern uint32_t Com_count;

extern Com_Server_t Com_Server_data;


void Com_Init(void);
void Com_Server(void);
void Com_Server_EXIT(void);
uint8_t   Com_Server_Seach(const char *dat);
void Com_Analyze_Package(const char *rec_data);

#endif

