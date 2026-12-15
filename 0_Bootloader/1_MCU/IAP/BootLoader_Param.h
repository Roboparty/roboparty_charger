
#ifndef __BootLoader_Param_h__
#define __BootLoader_Param_h__

#include "sys.h"
#include "iap.h"


/* 参数数据结构体 */
typedef struct BootLoader_str
{
	u32 ParameterWritten;	// 参数已写入过，区分与第一次刷机后所有参数一片空白
	u16 SizeParameter;		// 参数大小，当参数大小发生变化是，将恢复出厂设置
	
	/* 控制器参数 */	
	
}BootLoader_str;

extern BootLoader_str BootLoader_Param;

void BootLoader_Param_init(void);
u8   BootLoader_Param_default(void);
void BootLoader_Param_Print(void);
void BootLoader_Param_Read(void);
void BootLoader_Param_Write(void);



#endif


