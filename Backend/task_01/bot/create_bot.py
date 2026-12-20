from decouple import config
from aiogram import Bot, Dispatcher
from aiogram.client.default import DefaultBotProperties
from aiogram.enums import ParseMode

BOT_TOKEN = config('BOT_TOKEN')
PORT = int(config('PORT'))
WEBHOOK_BASE_URL = config('WEBHOOK_BASE_URL')
ADMIN_ID = config("ADMIN_ID")

bot = Bot(BOT_TOKEN, default=DefaultBotProperties(parse_mode=ParseMode.HTML))
dp = Dispatcher()