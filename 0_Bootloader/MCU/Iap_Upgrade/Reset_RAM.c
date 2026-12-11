/**************************************************************************************
* 
* 作者：星希望（QQ：411057286）（待完善）
* 2016年1月14日
**************************************************************************************/
#include "Reset_RAM.h"
#include "main.h"
#include <stdio.h>
#include <string.h>

Reset_RAM_t *Reset_RAM = (Reset_RAM_t*) Reset_RAM_ADDR;

/**************************************************************************************
 * 不使用重启
 **************************************************************************************/
void Reset_RAM_disable (void)
{
	Reset_RAM->HEAD = 0;

	Reset_RAM->next_boot = next_boot_default;

	Reset_RAM->voice_cfg = 0;
}

/**************************************************************************************
 * 重启后
 * 跳转到某界面
 * 是否播报开机铃声		：0不不播报，1播报
 * 是否播报蓝牙已连接铃声	：0不不播报，1播报
 **************************************************************************************/
void Reset_RAM_set (next_boot_em next_boot, uint8_t voice_hello, uint8_t voice_bt_connect)
{
	Reset_RAM->HEAD = Reset_RAM_HEAD;

	Reset_RAM->next_boot = next_boot;

	Reset_RAM->voice_cfg = 0;
	Reset_RAM->voice_cfg |= voice_hello? voice_cfg_hello:0;
	Reset_RAM->voice_cfg |= voice_bt_connect? voice_cfg_bt_connect:0;
}

/**************************************************************************************
 * 校验参数完整性
 * 0：成功
 * 1：失败
 **************************************************************************************/
uint8_t Reset_RAM_check ()
{
	if (Reset_RAM->HEAD == Reset_RAM_HEAD)
	{
		return 0;
	}
	else
	{
		return 1;
	}
}


