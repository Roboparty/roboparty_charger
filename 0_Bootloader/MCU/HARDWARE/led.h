/*********************************************************************************
* 
*********************************************************************************/
#ifndef __key_H__
#define __key_H__

#include "sys.h"

#define LED_1 	PAout(6)
#define LED_2 	PAout(7)
#define LED_3 	PBout(0)

#define LED_ON 	0
#define LED_OFF 1

void LED_Init(void);
void LED_test(void);

#endif



