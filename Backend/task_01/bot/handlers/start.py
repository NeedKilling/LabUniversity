from aiogram import Router
from aiogram.types import Message
from aiogram.filters import CommandStart, Command

router = Router()

@router.message(CommandStart())
async def command_start_handler(message: Message) -> None:
    await message.answer(f"Привет, <b>{message.from_user.full_name}</b> че как?")

@router.message(Command("my_tgname"))
async def command_tgname_handler(message: Message) -> None:
    await message.answer(f"Ваш тг ник <b>{message.from_user.username}</b>")

@router.message()
async def echo_handler(message: Message) -> None:
    await message.answer(f"Повторяю <b>{message.text}</b>")