/***********************************************************************
* 驱动
*
* 作者：星希望532（xxing532）
* 日期：2024年7月19日
***********************************************************************/
#include "COM_B_fun.h"
#include "Com_B_Server.h"
#include "Com_B_Send_fun.h"
#include "Iap_Upgrade.h"
#include "Boot_Config.h"
#include "stdio.h"
#include "delay.h"
#include "PagManage.h"


/***********************************************************************
 * 收到 询问设备信息
 * 需要 回复硬件信息
 * 此代码需要保持 bootloader 与 App 一致
 ***********************************************************************/
Com_B_RES_em CMD_Fun_AskDevInfo (Com_B_Role_em Role_TX, uint8_t *data, uint16_t len)
{
	char temp[32];
	char arr[128];

	memset(arr, 0, sizeof arr);

	/* 型号MD */
	strcpy(temp, "MD:"); strcat(temp, My_HardInfo); strcat(temp, ";");
	temp[10] = 0;
	strcat(arr, temp);

	/* boot版本号BO */
	strcpy(temp, "BO:"); strncat(temp, Boot_Cfg.SoftwareDate, 10); strcat(temp, ";");
	temp[10] = 0;
	strcat(arr, temp);

	Com_B_send_pack(My_Role, Role_TX, CMD_RspAskDevInfo, arr, strlen(arr));
	return RES_default;
}

/***********************************************************************
 * 收到 回复硬件信息
 * 需要 解析
 ***********************************************************************/
static void CMD_Fun_RspAskDevInfo_Robot_Master(uint8_t *data, uint16_t len)
{

}

static void CMD_Fun_RspAskDevInfo_PC_USB (uint8_t *data, uint16_t len)
{

}


Com_B_RES_em CMD_Fun_RspAskDevInfo (Com_B_Role_em Role_TX, uint8_t *data, uint16_t len)
{
	switch( Role_TX )
	{
		case Role_Robot_Master	: CMD_Fun_RspAskDevInfo_Robot_Master(data, len);break;
		case Role_PC_USB		: CMD_Fun_RspAskDevInfo_PC_USB(data, len);		break;

		default:  break;
	}
	return RES_default;
}

/***********************************************************************
*
***********************************************************************/
Com_B_RES_em CMD_Fun_NACK (Com_B_Role_em Role_TX, uint8_t *data, uint16_t len)
{
	switch( Role_TX )
	{
		case Role_Robot_Master	: Com_B_pack.ACK_count_Robot++;			break;
		case Role_PC_USB		: Com_B_pack.ACK_count_PC_USB++;		break;
		case Role_broadcast		: Com_B_pack.ACK_count_broadcast++;		break;
		
		default:  break;
	}

	return RES_default;
}

Com_B_RES_em CMD_Fun_ACK (Com_B_Role_em Role_TX, uint8_t *data, uint16_t len)
{
	switch( Role_TX )
	{
		case Role_Robot_Master	: Com_B_pack.NAK_count_Robot++;			break;
		case Role_PC_USB		: Com_B_pack.NAK_count_PC_USB++;		break;
		case Role_broadcast		: Com_B_pack.NAK_count_broadcast++;		break;
		
		default:  break;
	}
	return RES_default;
}

/***********************************************************************
 * 收到 询问状态信息
 * 需要 回复状态信息
 ***********************************************************************/
Com_B_RES_em CMD_Fun_AskSta (Com_B_Role_em Role_TX, uint8_t *data, uint16_t len)
{
	switch( Com_B_pack.Role_TX )
	{
		case Role_Robot_Master	: 	break;
		case Role_PC_USB		: 	break;
		case Role_broadcast		: 	break;

		default:  break;
	}
//	Com_B_send_RspAskSta_pack(Role_TX);
	return RES_default;
}

Com_B_RES_em CMD_Fun_RspAskSta (Com_B_Role_em Role_TX, uint8_t *data, uint16_t len)
{
	CMD_Fun_AskSta (Role_TX, data, len);
	return RES_default;
}

Com_B_RES_em CMD_Fun_Set (Com_B_Role_em Role_TX, uint8_t *data, uint16_t len)
{

	return RES_Ok;
}

Com_B_RES_em CMD_Fun_text (Com_B_Role_em Role_TX, uint8_t *data, uint16_t len)
{
	#include "Com_Server.h"
	Com_rec_n_byte (data, len);
	return RES_Ok;
}

/********************************* Upgrade ****************************************/
Com_B_RES_em CMD_Fun_Upgrade_Begin (Com_B_Role_em Role_TX, uint8_t *data, uint16_t len)
{
	uint8_t res = RES_Ok;

	// 提取文件名： MCU.bin;1234;5678;
	uint8_t *find1, *find2, *find3;
	find1 = strstr(data, ";");
	find2 = strstr(find1+1, ";");
	find3 = strstr(find2+1, ";");
	if( find1 && find2 && find3 )
	{
		memcpy(Com_B_Upgrade.Name, data, find1-data);		// 文件名
		Com_B_Upgrade.Size = atol(find1+1);						// 文件大小
		Com_B_Upgrade.Crc  = atoi(find2+1);						// 文件CRC
	}
	else
	{
		return RES_Data_Err;
	}

	// 如果是Pico.c固件，则重启进入app
	if( strstr(Com_B_Upgrade.Name, "Pico.c") )
	{
		Debug_SendString("Jump to APP\r\n");
		Pag_load( Pag_load_app );
		return RES_default;
	}

	// 如果是MCU.bin固件，继续
	if( strstr(Com_B_Upgrade.Name, "MCU.bin") )
	{
		Com_B_Upgrade.Addr = FLASH_APP1_ADDR;

		// boot 升级标志
		if( App1_sta.OK )
		{
			App1_sta.Size = 0;
			App1_sta.OK   = 0;
			App1_sta.crc  = 0;
			App1_sta_Write();
		}
	}

	Pag_load( Pag_download_PC );

	if (strlen (Com_B_Upgrade.Name) > 0)
	{
		Com_B_Upgrade.HasRec   = 0;
		Com_B_Upgrade.pack_num_need = 0;

//		taskENTER_CRITICAL();        //进入临界区

		Debug_SendString("FileName: "); Debug_SendString(Com_B_Upgrade.Name); Debug_SendString("\r\n");
		Debug_SendString("FileSize: "); Debug_SendDec(Com_B_Upgrade.Size); Debug_SendString(" Byte\r\n");
		Debug_SendString("FileCrc : "); Debug_SendDec(Com_B_Upgrade.Crc); Debug_SendString("\r\n");

		/* write to file */
		res = COM_B_IAP_Begin_handler (Com_B_Upgrade.Name, Com_B_Upgrade.Addr, Com_B_Upgrade.Size, Com_B_Upgrade.Crc);

//		taskEXIT_CRITICAL();        //退出临界区

		if( res != 0 )	return RES_IO_Err;
		else			return RES_Ok;
	}
	else
	{
		return RES_Data_Err;
	}
}

Com_B_RES_em CMD_Fun_Upgrade_data (Com_B_Role_em Role_TX, uint8_t *data, uint16_t len)
{
	uint8_t res;
	Com_B_Upgrade.pack_num = data[0]<<8 | data[1];

	if( Com_B_Upgrade.Size == 0 )
	{
		return RES_no_permission;
	}
	if( Com_B_Upgrade.pack_num < Com_B_Upgrade.pack_num_need )	// 之前的帧
	{
		return RES_Ok;
	}
	if( Com_B_Upgrade.pack_num > Com_B_Upgrade.pack_num_need )	// 不是我需要的帧
	{
		Com_B_send_NACK(My_Role, Role_TX, Com_B_pack.CMD, RES_Data_Err, Com_B_Upgrade.pack_num_need, Com_B_pack.CRC_calcu);
		return RES_default;
	}
	else														// 我需要的帧
	{
		Com_B_Upgrade.offset 		= Com_B_Upgrade.pack_num * 1024;
		Com_B_Upgrade.buff   		= data + 2;
		Com_B_Upgrade.pick_size		= len - 2;

		/* write to file */
		res = COM_B_IAP_data_handler (Com_B_Upgrade.Name, Com_B_Upgrade.Addr + Com_B_Upgrade.offset, Com_B_Upgrade.buff, Com_B_Upgrade.pick_size);
		if( res == 0 )
		{
			Com_B_Upgrade.pack_num_need++;
			Com_B_Upgrade.HasRec += Com_B_Upgrade.pick_size;
			return RES_Ok;
		}
		else
		{
			return RES_IO_Err;
		}
	}
}

Com_B_RES_em CMD_Fun_Upgrade_End (Com_B_Role_em Role_TX, uint8_t *data, uint16_t len)
{
	Com_B_RES_em res;

	/* CRC校验 */
	uint16_t crc = CRC16_Modbus ((uint8_t*)Com_B_Upgrade.Addr, Com_B_Upgrade.Size);
	if(Com_B_Upgrade.Crc != crc || Com_B_Upgrade.Crc == 0)	// CRC校验失败
	{
		Debug_SendString("Err Crc: "); Debug_SendDec(Com_B_Upgrade.Crc); Debug_SendString(" != "); Debug_SendDec(crc); Debug_SendString("\r\n");

		// 如果是MCU.bin固件
		if( strstr(Com_B_Upgrade.Name, "MCU.bin") )
		{
			// boot 升级标志
			if( App1_sta.OK )
			{
				App1_sta.Size = 0;
				App1_sta.OK   = 0;
				App1_sta.crc  = 0;
				App1_sta_Write();
			}

			Debug_SendString("Upgrade MCU.bin Err\r\n");
		}

		delay_ms(5);
		Com_B_send_NACK(My_Role, Com_B_pack.Role_TX, Com_B_pack.CMD, RES_IO_Err, 0, Com_B_pack.CRC_calcu);

		res = RES_default;
	}
	else													// CRC校验成功
	{
		// 如果是MCU.bin固件
		if( strstr(Com_B_Upgrade.Name, "MCU.bin") )
		{
			// boot 升级标志
			if( App1_sta.OK != 1)
			{
				App1_sta.Size = Com_B_Upgrade.Size;
				App1_sta.OK   = 1;
				App1_sta.crc  = Com_B_Upgrade.Crc;
				App1_sta_Write();
			}

			Com_B_send_ACK(My_Role, Com_B_pack.Role_TX, Com_B_pack.CMD, 0, Com_B_pack.CRC_calcu);

			delay_ms(5);

			Debug_SendString("Upgrade MCU.bin OK\r\n");
		}

		COM_B_IAP_End_handler ();

		Pag_load( Pag_boot_timer_down );	// 开机倒计时

		res = RES_default;
	}

	Com_B_Upgrade.Size = 0;

	return res;
}
