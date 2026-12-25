from decouple import config
from sqlalchemy.ext.asyncio import create_async_engine, async_sessionmaker, AsyncAttrs
from sqlalchemy.orm import DeclarativeBase, declared_attr, mapped_column, Mapped
from typing import Annotated
import sqlalchemy.orm as sqlA
from sqlalchemy import func , false
from datetime import datetime


DATABASE_URL = config("DATABASE_URL")

engine = create_async_engine(DATABASE_URL)
async_sessionmaker = async_sessionmaker(engine,expire_on_commit=False)


id_pk = Annotated[
    int,
    mapped_column(
        primary_key=True
    )
]
createdAt = Annotated[
    datetime, 
    mapped_column(
        server_default=func.now(),
        nullable=False
    )
]
updatedAt = Annotated[
    datetime,
    mapped_column(
        server_default = func.now(),
        onupdate=datetime.now, 
        nullable=False
    )
]
isDeleted = Annotated[
    bool,
    mapped_column(
        server_default = false(),
        nullable=False
    )
]

class Base(AsyncAttrs, DeclarativeBase):
    __abstract__  = True

    @declared_attr.directive
    def __tablename__(cls) -> str:
        return f"{cls.__name__.lower()}s"  # класс -> название  таблиц
    
    id: Mapped[id_pk]
    createdAt: Mapped[createdAt]
    updatedAt: Mapped[updatedAt]
    isDeleted: Mapped[isDeleted]
