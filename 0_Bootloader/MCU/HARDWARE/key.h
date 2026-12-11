/*********************************************************************************
* 
*********************************************************************************/
#ifndef __key_H__
#define __key_H__

#include "sys.h"

#define key_1_read() 	PAin(5)

/* 按键枚举 */
typedef enum
{
	Key_None		= 0,

	Key_1		,
	Key_1_L		,

}Key_code_em;


void key_Init(void);//初始化
uint8_t key_ON_io(void);
Key_code_em key_read(void);



#endif



