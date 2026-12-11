/***************************************************************************
* 
***************************************************************************/
#ifndef __Com_CMD_fun_H__
#define __Com_CMD_fun_H__

#include "stdint.h"

/**********************************************
 * 命令 结构体
 **********************************************/
typedef const struct
{
	char *CMD;					//命令
	uint8_t (*Program) (const char*);	//命令服务函数
	char *note;					//说明
} Com_CMD_t;

extern const Com_CMD_t Com_CMD_list[];

uint16_t Com_CMD_get_count (void);


#endif
