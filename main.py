import os
import time
from datetime import datetime
#import pygame
#import pygame.locals
import tkinter as tk

XY = 540
Build = "1"

Running = True

AddFile = "Idk"

#def ClockApp():
    #pygame.init()
    #ClockDisplay = pygame.display.set_mode((XY, XY))
    #pygame.display.set_caption("Clock")
    #ClockDisplay.fill((155, 155, 155))
    #pygame.display.update()

def Close():
    global Running
    Running = False
    raise SystemExit

def LoadWrite():
    Amount = len(AddFile)

    for i in range (1, Amount + 1):
        print("|", end="")
        time.sleep(2)

    print("\n")
    BootCommand()

def BuildNo():
    print("Termos Build:", Build)
    BootCommand()

def TimeNo():
    Timer = datetime.now().strftime("%H:%M")
    print(Timer)
    BootCommand()

def ListCom():
    print("\n #Time - Displays Time \n #Info - Build Info \n #Commands - What you are seeing. \n #Write - Writes to File. \n #Clock - App for Clock. \n")
    BootCommand()

def MissingNo():
    print("\nWhat Number?")
    BootCommand()

def Write():
    global AddFile
    AddFile = input("Add to File: ")
    with open("Text.txt", "a") as Note:
        Note.write(AddFile + "\n")
    LoadWrite()
    BootCommand()


def Read():
    with open("Text.txt") as RT:
        OutRead = RT.read()
        print(OutRead)
        BootCommand()

def BootCommand():
    print("What would you like to do?\n")
    
    An = input("Input: ")
        
    if (An == "#Time"):
        TimeNo()
        
    elif (An == "#Info"):
        BuildNo()
    
    elif (An == "#Commands"):
        ListCom()

    elif (An == "#MissingNo"):
        MissingNo()
    
    elif (An == "#Write"):
        Write()

    #elif (An == "#Clock"):
        #ClockApp()

    elif (An == "#Read"):
        Read()
    
    elif (An == "#Close"):
        Close()

    else:
        BootCommand()


BuildNo()

BootCommand()

while Running:
    time.sleep(0.1)