#ifndef __Com_B_Send_fun_H__
#define __Com_B_Send_fun_H__

#include "Com_B_Server.h"
#include "stdint.h"


void Com_B_send_byte(Com_B_Role_em Role_RX, unsigned char dat);
void Com_B_send_n_byte(Com_B_Role_em Role_RX, char* dat, int n);
void Com_B_send_string(Com_B_Role_em Role_RX, char* dat);

void Com_B_Send_task(void);//


void Com_B_Send_AskSta(Com_B_Role_em Role_RX);

#endif














