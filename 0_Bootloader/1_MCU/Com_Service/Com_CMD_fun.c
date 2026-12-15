/***************************************************************************
* 
* 
*
*
* 修订记录：
*
*
* 作者：韦兴旺
* 日期：2023年2月15日
***************************************************************************/
#include "Com_io.h"
#include "Com_CMD_fun.h"
#include "Com_Server.h"
#include "stmflash.h"
#include "string.h"
#include "usart.h"
#include "delay.h"
#include "stdio.h"
#include "stdlib.h"
#include "Iap_Upgrade.h"
#include "Boot_Config.h"
#include "PagManage.h"
#include "Reset_RAM.h"


/*****************************************
 * 打印配置
 *****************************************/
uint8_t Cmd_if_config (const char *dat)
{
	delay_ms(20);
	App_sta_Print ();
	Boot_Cfg_Print ();

	return 0;
}

/******************************** 基本命令 ***************************************/

/*****************************************
 * help
 * 列出命令列表
 *****************************************/
uint8_t Cmd_help (const char *dat)
{
	uint16_t i;

	Debug_SendString(" CMD_list:\r\n");
	for (i = 0; i < Com_Server_data.Cmd_count; i++)
	{
		Debug_SendString((u8*)Com_CMD_list[i].CMD); Debug_SendString("\t"); Debug_SendString((u8*)Com_CMD_list[i].note); Debug_SendString("\r\n");
	}
	return 0;
}

/*****************************************
 * 重启
 *****************************************/
uint8_t Cmd_reset (const char *dat)
{
	NVIC_SystemReset();

	Debug_SendString("fail\r\n");
	return 0;
}

/*****************************************
 * 开机
 * 如果插上USB，正在充电时，可以用该指令唤醒开机
 *****************************************/
uint8_t Cmd_power_on (const char *dat)
{
	Pag_load( Pag_PWER_ON );
	return 0;
}

/******************************* 测试命令 **************************************/

uint8_t Cmd_test (const char *dat)
{

	return 0;
}


const Com_CMD_t Com_CMD_list[] = /* 基本库 */
{
	/*  */
	{ "if config", 				Cmd_if_config, 			"if_config" },

	/* 基本命令 */
	{ "help", 					Cmd_help, 				"help" },		// 列出命令列表
	{ "reset", 					Cmd_reset, 				"reset" },			// 重启

	/* BootLoader */
	{ "power on", 				Cmd_power_on, 			"power on" },		// 开机

	/* 测试命令 */
	{ "test",  					Cmd_test, 				"Cmd_test" },			// 测试函数
};

uint16_t Com_CMD_get_count (void)
{
	return (sizeof Com_CMD_list) / (sizeof(Com_CMD_t));
}


