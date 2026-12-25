from sqlalchemy import ForeignKey, text, Text, BigInteger
from sqlalchemy.orm import relationship, Mapped, mapped_column
from db import Base
from datetime import date

class User(Base):
    telegram_id: Mapped[int] = mapped_column(BigInteger, unique=True, nullable=False)
    username: Mapped[str | None] = mapped_column(Text,nullable=True)
    firstname: Mapped[str] = mapped_column(Text, nullable=False)
    lastname: Mapped[str | None] = mapped_column(Text, nullable=True)
    avatar: Mapped[str | None] = mapped_column(Text, nullable = True)
    auth_key: Mapped[str] = mapped_column(Text, unique=True, nullable=False)


def __str__(self):
    return (f"{self.__class__.__name__}(id={self.id}, "
                f"first_name={self.first_name!r},"
                f"last_name={self.last_name!r})")
def __repr__(self):
    return str(self)