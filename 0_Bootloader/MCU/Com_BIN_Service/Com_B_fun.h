#ifndef __COM_B_fun_H__
#define __COM_B_fun_H__

#include "Com_B_Server.h"
#include "string.h"
#include "stdint.h"
#include "stdlib.h"

Com_B_RES_em CMD_Fun_NACK (Com_B_Role_em Role_TX, uint8_t *data, uint16_t len);
Com_B_RES_em CMD_Fun_ACK (Com_B_Role_em Role_TX, uint8_t *data, uint16_t len);

Com_B_RES_em CMD_Fun_AskDevInfo (Com_B_Role_em Role_TX, uint8_t *data, uint16_t len);
Com_B_RES_em CMD_Fun_RspAskDevInfo (Com_B_Role_em Role_TX, uint8_t *data, uint16_t len);

Com_B_RES_em CMD_Fun_AskSta (Com_B_Role_em Role_TX, uint8_t *data, uint16_t len);
Com_B_RES_em CMD_Fun_RspAskSta (Com_B_Role_em Role_TX, uint8_t *data, uint16_t len);

Com_B_RES_em CMD_Fun_Set (Com_B_Role_em Role_TX, uint8_t *data, uint16_t len);
Com_B_RES_em CMD_Fun_RT_set (Com_B_Role_em Role_TX, uint8_t *data, uint16_t len);
Com_B_RES_em CMD_Fun_Prog_bt (Com_B_Role_em Role_TX, uint8_t *data, uint16_t len);

Com_B_RES_em CMD_Fun_text (Com_B_Role_em Role_TX, uint8_t *data, uint16_t len);

Com_B_RES_em CMD_Fun_Upgrade_Begin (Com_B_Role_em Role_TX, uint8_t *data, uint16_t len);
Com_B_RES_em CMD_Fun_Upgrade_data (Com_B_Role_em Role_TX, uint8_t *data, uint16_t len);
Com_B_RES_em CMD_Fun_Upgrade_End (Com_B_Role_em Role_TX, uint8_t *data, uint16_t len);

Com_B_RES_em CMD_Fun_OTA_Begin (Com_B_Role_em Role_TX, uint8_t *data, uint16_t len);
Com_B_RES_em CMD_Fun_OTA_data (Com_B_Role_em Role_TX, uint8_t *data, uint16_t len);
Com_B_RES_em CMD_Fun_OTA_End (Com_B_Role_em Role_TX, uint8_t *data, uint16_t len);

#endif

