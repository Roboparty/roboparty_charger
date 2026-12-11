/**********************************************************************
* 屏幕显示 页面管理
*
* 作者：星希望（QQ：411057286）
* 日期：2016年8月16日
***********************************************************************/
#include "PagManage.h"

PagManage_t PagMge = {
	.Pag_run = Pag_PWER_ON,
	.Form_Load = 1,
	.Data_Refresh = 1,
	.Form_UnLoad = 0,
};

/*****************************************************************************
* 页面管理 入口
*****************************************************************************/
void PagManage()
{
	static void (*Pag_run_temp)(void);
  	
	/* 检查页面是否发生变化 */
	if( Pag_run_temp != PagMge.Pag_run )
	{
		Pag_run_temp = PagMge.Pag_run;
		PagMge.Form_Load = 1;
		PagMge.Data_Refresh = 1;
		PagMge.Form_UnLoad = 1;
	}
	
	/* 运行当前页面 */
//	PagMge.Pag_run();
}

/*********************************
* 加载某一个页面
*********************************/
uint8_t if_Form_Load(void)
{
	if(PagMge.Form_Load)
	{
		PagMge.Form_Load = 0;
		PagMge.Form_UnLoad = 0;
		return 1;
	}
	else
	{
		return 0;
	}
}


uint8_t if_Data_Refresh(void)
{
	if(PagMge.Data_Refresh)
	{
		PagMge.Data_Refresh = 0;
		return 1;
	}
	else
	{
		return 0;
	}
}

uint8_t if_Form_UnLoad(void)
{
	if(PagMge.Form_UnLoad)
	{
		PagMge.Form_UnLoad = 0;
		return 1;
	}
	else
	{
		return 0;
	}
}

/*********************************
* 加载某一个页面
*********************************/
void Pag_load( void (*Pag_fun)(void) )
{	
	PagMge.Pag_run = Pag_fun;
	PagMge.Form_Load = 1;
	PagMge.Data_Refresh = 1;
	PagMge.Form_UnLoad = 1;
}

/*****************************************************************************
* 页面 模板
* 按键测试
* 定时器测试
*****************************************************************************/
void Pag_Demo_()
{	
	/* 加载页面 */
	if( if_Form_Load() )
	{
		// 清屏
		
		PagMge.time_refresh = GetTime_100ms() + 4;
		PagMge.time_jump = GetTime_100ms() + 30*10;
	}
	
	/* 页面刷新 */
	if( if_Data_Refresh() )
	{


	}

	/* 按键响应 */
	Key_code_em key = key_read();
	if( key )
	{
		switch (key)
		{
			case Key_1		:		break;
			case Key_1_L	:		break;

			default:break;
		}
	}

	/* 定时刷新策略 */
	if( PagMge.time_refresh < GetTime_100ms() )
	{
		PagMge.time_refresh = GetTime_100ms() + 4;
		PagMge.Data_Refresh = 1;
	}

	/* 定时跳转策略 */
	if( PagMge.time_jump < GetTime_100ms() )
	{
		PagMge.time_jump = GetTime_100ms() + 3*10;
		Pag_load( Pag_desktop );
	}
	
  	/* 页面关闭 */
	if( if_Form_UnLoad() )
	{
	
	}
}

