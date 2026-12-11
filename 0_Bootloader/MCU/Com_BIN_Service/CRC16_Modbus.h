#ifndef __CRC16_Modbus_H__
#define __CRC16_Modbus_H__

#include "SYS.h"

uint16_t CRC16_Modbus(uint8_t *pBuf, uint32_t usLen);
uint16_t Check_Sum(uint8_t *pBuf, uint32_t usLen);

#endif 
