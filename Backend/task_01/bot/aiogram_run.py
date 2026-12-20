import logging
from aiogram.types import BotCommand, BotCommandScopeDefault
from aiohttp import web
from aiogram.webhook.aiohttp_server import SimpleRequestHandler, setup_application
import create_bot
from create_bot import bot, dp
from handlers.start import router as start_router

#команды 
async def set_commands():    
    commands = [BotCommand(command="start", description="Старт"), BotCommand(command="my_tgname", description = "Мой тг ник")]
    await bot.set_my_commands(commands, BotCommandScopeDefault())

#при старте бота с командами и хуком
async def on_start() -> None:
    await set_commands() 
    await bot.set_webhook(f'{create_bot.WEBHOOK_BASE_URL}/{create_bot.BOT_TOKEN}')
    await bot.send_message(chat_id=create_bot.ADMIN_ID, text="\tБот запущен")
#при остановке бота с удаление хука
async def on_stop() -> None:
    await bot.send_message(chat_id = create_bot.ADMIN_ID, text="\tБот остановлен")
    await bot.delete_webhook(drop_pending_updates=True)
    await bot.session.close()

def main() -> None:
    dp.include_router(start_router)

    dp.startup.register(on_start)
    dp.shutdown.register(on_stop)



    app = web.Application()

    webhook_requests_handler = SimpleRequestHandler(
        dispatcher=dp,
        bot = bot
    )

    webhook_requests_handler.register(app, path = f"/{create_bot.BOT_TOKEN}")

    setup_application(app, dp, bot=bot)

    web.run_app(app, host = "0.0.0.0", port = create_bot.PORT)


if __name__ == "__main__":
    logging.basicConfig(level = logging.INFO, format = '%(asctime)s - %(name)s - %(levelname)s - %(message)s')
    logger = logging.getLogger(__name__)
    main()