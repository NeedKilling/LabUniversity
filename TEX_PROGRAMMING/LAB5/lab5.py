"""Практикум по масштабированию блокчейн-технологий: 15 заданий."""

from __future__ import annotations

import hashlib
import random
from dataclasses import dataclass, field
from typing import Iterable


def sha256(text: str) -> str:
    """Вернуть SHA-256-хэш строки в шестнадцатеричном виде."""
    return hashlib.sha256(text.encode()).hexdigest()


# Задание 1
def transactions_per_hour(networks: dict[str, int]) -> tuple[dict[str, int], str]:
    """Рассчитать число транзакций за час и определить сеть-лидера."""
    hourly = {name: tps * 3600 for name, tps in networks.items()}
    leader = max(hourly, key=hourly.get)
    return hourly, leader


# Задание 2
def read_operations_range(
    writes_per_second: int,
    min_reads_per_write: int = 100,
    max_reads_per_write: int = 10_000,
) -> tuple[int, int]:
    """Вернуть минимальное и максимальное число операций чтения в секунду."""
    return (
        writes_per_second * min_reads_per_write,
        writes_per_second * max_reads_per_write,
    )


# Задание 3
@dataclass(frozen=True)
class Block:
    """Простой блок, хранящий хэш предыдущего блока."""

    index: int
    data: str
    prev_hash: str
    hash: str = field(init=False)

    def __post_init__(self) -> None:
        object.__setattr__(self, "hash", self.calculate_hash())

    def calculate_hash(self) -> str:
        return sha256(f"{self.index}{self.data}{self.prev_hash}")


def build_blockchain(data_items: Iterable[str]) -> list[Block]:
    """Построить цепочку блоков; первый элемент становится генезис-блоком."""
    chain: list[Block] = []
    for index, data in enumerate(data_items):
        prev_hash = "0" if index == 0 else chain[-1].hash
        chain.append(Block(index, data, prev_hash))
    return chain


# Задание 5
def mine(data: str, difficulty: int) -> tuple[int, str]:
    """Найти nonce, при котором хэш начинается с difficulty нулей."""
    if difficulty < 0:
        raise ValueError("Сложность не может быть отрицательной")

    prefix = "0" * difficulty
    nonce = 0
    while True:
        block_hash = sha256(f"{data}{nonce}")
        if block_hash.startswith(prefix):
            return nonce, block_hash
        nonce += 1


# Задание 6
def merkle_root(transactions: Iterable[str]) -> str:
    """Построить корень дерева Меркла для непустого списка транзакций."""
    level = [sha256(transaction) for transaction in transactions]
    if not level:
        raise ValueError("Список транзакций не должен быть пустым")

    while len(level) > 1:
        if len(level) % 2:
            level.append(level[-1])
        level = [
            sha256(level[index] + level[index + 1])
            for index in range(0, len(level), 2)
        ]
    return level[0]


# Задание 7
def is_51_percent_attack(hash_power_share: float) -> bool:
    """Определить, контролирует ли участник более половины мощности сети."""
    return hash_power_share > 0.5


# Задание 8
def build_tangle(transaction_count: int, seed: int = 42) -> dict[int, list[int]]:
    """Создать воспроизводимую структуру Tangle."""
    if transaction_count < 2:
        raise ValueError("Для Tangle нужны как минимум две транзакции")

    rng = random.Random(seed)
    tangle = {0: [], 1: []}
    for transaction_id in range(2, transaction_count):
        tangle[transaction_id] = rng.sample(range(transaction_id), 2)
    return tangle


# Задание 9
def confirmation_time(transaction_count: int, coefficient: float = 1000) -> float:
    """Рассчитать условное время подтверждения транзакции."""
    if transaction_count <= 0:
        raise ValueError("Число транзакций должно быть положительным")
    return coefficient / transaction_count


# Задание 10
Transaction = dict[str, str | int]


def index_address(
    transactions: Iterable[Transaction], address: str
) -> tuple[list[Transaction], int]:
    """Найти транзакции адреса и рассчитать его итоговый баланс."""
    related: list[Transaction] = []
    balance = 0
    for transaction in transactions:
        sender = transaction["from"]
        recipient = transaction["to"]
        amount = int(transaction["amount"])
        if sender == address or recipient == address:
            related.append(transaction)
        if recipient == address:
            balance += amount
        if sender == address:
            balance -= amount
    return related, balance


# Задание 11
def subgraph_statistics(
    request_log: Iterable[tuple[str, int]],
) -> tuple[dict[str, int], str, int]:
    """Суммировать запросы, найти лидера и общее число запросов."""
    totals: dict[str, int] = {}
    for subgraph, count in request_log:
        totals[subgraph] = totals.get(subgraph, 0) + count
    if not totals:
        raise ValueError("Журнал запросов не должен быть пустым")
    busiest = max(totals, key=totals.get)
    return totals, busiest, sum(totals.values())


# Задание 12
def sign(message: str, private_key: str) -> str:
    """Создать учебную подпись из сообщения и приватного ключа."""
    return sha256(message + private_key)


def verify(message: str, private_key: str, signature: str) -> bool:
    """Проверить учебную подпись."""
    return sign(message, private_key) == signature


# Задание 13
def quantum_states(qubit_count: int) -> int:
    """Рассчитать число состояний, представимых заданным числом кубитов."""
    if qubit_count < 0:
        raise ValueError("Число кубитов не может быть отрицательным")
    return 2**qubit_count


# Задание 14
def prime_factors(number: int) -> list[int]:
    """Разложить положительное целое число на простые множители."""
    if number < 2:
        return []

    factors: list[int] = []
    divisor = 2
    while divisor * divisor <= number:
        while number % divisor == 0:
            factors.append(divisor)
            number //= divisor
        divisor += 1
    if number > 1:
        factors.append(number)
    return factors


# Задание 15
def forecast_qubits(generations: Iterable[int]) -> tuple[list[float], float, int]:
    """Рассчитать коэффициенты роста, их среднее и следующий прогноз."""
    values = list(generations)
    if len(values) < 2 or any(value <= 0 for value in values):
        raise ValueError("Нужны минимум два положительных значения")

    growth_rates = [
        current / previous for previous, current in zip(values, values[1:])
    ]
    average_growth = sum(growth_rates) / len(growth_rates)
    forecast = round(values[-1] * average_growth)
    return growth_rates, average_growth, forecast


def print_heading(number: int, title: str) -> None:
    print(f"\n{'=' * 8} Задание {number}. {title} {'=' * 8}")


if __name__ == "__main__":
    print_heading(1, "Пропускная способность записи")
    networks = {"Ethereum": 30, "Binance Smart Chain": 160, "Solana": 50_000}
    hourly, leader = transactions_per_hour(networks)
    for name, count in hourly.items():
        print(f"{name}: {count:,} транзакций/час")
    print(f"Лидер: {leader}")

    print_heading(2, "Соотношение операций чтения к записи")
    writes = 500
    minimum_reads, maximum_reads = read_operations_range(writes)
    print(f"Записей в секунду: {writes:,}")
    print(f"Минимум чтений/с: {minimum_reads:,}")
    print(f"Максимум чтений/с: {maximum_reads:,}")

    print_heading(3, "Простейший блокчейн из блоков")
    chain = build_blockchain(["Genesis", "Transaction 1", "Transaction 2"])
    for block in chain:
        print(
            f"Блок {block.index}: hash={block.hash[:16]}... "
            f"prev={block.prev_hash[:16]}..."
        )

    print_heading(4, "SHA-256")
    text = "blockchain"
    print(f"SHA-256('{text}') =")
    print(sha256(text))

    print_heading(5, "Proof-of-Work")
    difficulty = 4
    nonce, block_hash = mine("block1", difficulty)
    print(f"difficulty={difficulty}, nonce={nonce}")
    print(f"hash={block_hash}")

    print_heading(6, "Корень дерева Меркла")
    print(f"Merkle root: {merkle_root(['tx1', 'tx2', 'tx3', 'tx4'])}")

    print_heading(7, "Вероятность атаки 51%")
    for share in (0.3, 0.51, 0.49, 0.6):
        status = "УГРОЗА (атака 51%)" if is_51_percent_attack(share) else "безопасно"
        print(f"Доля мощности {share:.0%}: {status}")

    print_heading(8, "Tangle (DAG)")
    for transaction_id, confirmed in build_tangle(6).items():
        if confirmed:
            print(f"Транзакция {transaction_id} подтверждает: {confirmed}")
        else:
            print(f"Транзакция {transaction_id} подтверждает: — (начальная)")

    print_heading(9, "Время подтверждения")
    for count in (10, 100, 1000):
        print(
            f"n={count:4} транзакций -> "
            f"время подтверждения = {confirmation_time(count):.2f} усл.ед."
        )

    print_heading(10, "Индексатор транзакций")
    transactions: list[Transaction] = [
        {"from": "Alice", "to": "Bob", "amount": 50},
        {"from": "Bob", "to": "Alice", "amount": 20},
        {"from": "Alice", "to": "Carol", "amount": 10},
        {"from": "Carol", "to": "Bob", "amount": 15},
    ]
    address = "Alice"
    related, balance = index_address(transactions, address)
    print(f"Транзакции {address} ({len(related)}):")
    for transaction in related:
        print(
            f"  {transaction['from']} -> {transaction['to']}: "
            f"{transaction['amount']}"
        )
    print(f"Баланс {address}: {balance}")

    print_heading(11, "Статистика запросов по сабграфам")
    request_log = [
        ("uniswap", 8_000),
        ("aave", 5_000),
        ("compound", 4_500),
        ("uniswap", 4_500),
        ("aave", 3_500),
    ]
    totals, busiest, total_requests = subgraph_statistics(request_log)
    for subgraph, count in totals.items():
        print(f"{subgraph}: {count:,} запросов")
    print(f"Самый нагруженный: {busiest}")
    print(f"Всего запросов: {total_requests:,}")

    print_heading(12, "Цифровая подпись")
    message = "Перевести 10 монет Bob"
    private_key = "secret-key"
    signature = sign(message, private_key)
    print(f"Подпись: {signature[:24]} ...")
    print(f"Проверка верной подписи: {verify(message, private_key, signature)}")
    print(
        "Проверка при подмене сообщения: "
        f"{verify('Перевести 100 монет Bob', private_key, signature)}"
    )

    print_heading(13, "Кубиты: число состояний")
    for qubits in (1, 2, 8, 127):
        print(
            f"{qubits:3} кубит(ов): {quantum_states(qubits)} состояний одновременно "
            f"| классика: {qubits} состояний"
        )

    print_heading(14, "Классическая факторизация")
    for number in (15, 21, 91):
        factors = " x ".join(map(str, prime_factors(number)))
        print(f"{number} = {factors}")

    print_heading(15, "Дорожная карта кубитов")
    generations = [127, 433, 1121]
    rates, average_rate, forecast = forecast_qubits(generations)
    print(f"Поколения кубитов: {generations}")
    print(f"Коэффициенты роста: {[round(rate, 2) for rate in rates]}")
    print(f"Средний темп роста: x{average_rate:.2f}")
    print(f"Прогноз следующего поколения: ~{forecast} кубитов")
