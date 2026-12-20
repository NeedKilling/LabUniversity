"""Практическое занятие №2: задания разделов 2–5."""

from __future__ import annotations

import itertools
import random
import string
import sys
from functools import cache


# --- Раздел 2 ---

def task_2_1():
    # "0xfor" разбирается как "0xf or" -> [15]
    return [0xfor _ in "abc"]


def keyword_only(*, a, b):
    return a + b


def task_2_3():
    a, b = 1, 1
    c, d = 300000, 300000
    s1, s2 = "py", "py"
    s3 = "".join(["p", "y"])
    return (a is b, c is d), (s1 is s2, s1 == s3, s1 is s3)


def task_2_4(i: int) -> str:
    # слова записаны "по столбцам", шаг среза 3
    return "mcwuoocdwhe"[i::3]


def task_2_5():
    lst = ["a", "b", "c"]
    lst += "d"
    first = list(lst)
    errors = []
    for op in (lambda: lst + "d", lambda: _iadd_int(lst)):
        try:
            op()
        except TypeError as exc:
            errors.append(str(exc))
    return first, errors


def _iadd_int(lst):
    lst += 42


# --- Раздел 3 ---

def one_liners():
    random.seed(0)
    return {
        "3.1": list(map(int, ["1", "2", "3"])),
        "3.2": len(set("abracadabra")),
        "3.3": [1, 2, 3, 4][::-1],
        "3.4": [i for i, v in enumerate(["a", "b", "a", "c", "a"]) if v == "a"],
        "3.5": sum([10, 1, 20, 2, 30][::2]),
        "3.6": max(["a", "bbb", "cc"], key=len),
        "3.7": [n for n in range(1, 30) if n % sum(map(int, str(n))) == 0],
        "3.8": "".join(random.choices(string.ascii_letters, k=6)),
        "3.9": [(ch, len(list(g))) for ch, g in
                itertools.groupby("ABBCCCDEF")],
    }


# --- Раздел 4 ---

def generate_groups(prefixes=None, numbers=range(1, 9), years=("21",)):
    if prefixes is None:
        prefixes = ["ИВБО", "ИКБО", "ИНБО", "ИРБО", "ИСБО", "ИУБО"]
    return [
        f"{p}-{n:02d}-{y}"
        for p, n, y in itertools.product(prefixes, numbers, years)
    ]


def my_print(*args, sep=" ", end="\n", file=None, flush=False):
    if file is None:
        file = sys.stdout
    file.write(sep.join(str(arg) for arg in args) + end)
    if flush:
        file.flush()


def tea_decrypt(v, k):
    v0, v1 = v
    delta = 0x9E3779B9
    s = (delta * 32) & 0xFFFFFFFF
    k0, k1, k2, k3 = k
    for _ in range(32):
        v1 = (v1 - (((v0 << 4) + k2) ^ (v0 + s) ^ ((v0 >> 5) + k3))) & 0xFFFFFFFF
        v0 = (v0 - (((v1 << 4) + k0) ^ (v1 + s) ^ ((v1 >> 5) + k1))) & 0xFFFFFFFF
        s = (s - delta) & 0xFFFFFFFF
    return v0, v1


TEA_MESSAGE = """
E3238557 6204A1F8 E6537611 174E5747
5D954DA8 8C2DFE97 2911CB4C 2CB7C66B
E7F185A0 C7E3FA40 42419867 374044DF
2519F07D 5A0C24D4 F4A960C5 31159418
F2768EC7 AEAF14CF 071B2C95 C9F22699
FFB06F41 2AC90051 A53F035D 830601A7
EB475702 183BAA6F 12626744 9B75A72F
8DBFBFEC 73C1A46E FFB06F41 2AC90051
97C5E4E9 B1C26A21 DD4A3463 6B71162F
8C075668 7975D565 6D95A700 7272E637
"""


def task_4_3(key=(0, 4, 5, 1)):
    words = [int(w, 16) for w in TEA_MESSAGE.split()]
    plain = bytearray()
    for i in range(0, len(words), 2):
        v0, v1 = tea_decrypt(words[i:i + 2], key)
        plain += v0.to_bytes(4, "little") + v1.to_bytes(4, "little")
    return plain.decode("utf-32-le").rstrip("\x00").strip()


# --- Раздел 5 ---

def ham_dist(a: int, b: int) -> int:
    return bin(a ^ b).count("1")


def encode_val(nbits: int, rep: int, val: int) -> int:
    result = 0
    for i in range(nbits - 1, -1, -1):
        bit = (val >> i) & 1
        for _ in range(rep):
            result = (result << 1) | bit
    return result


def decode_val(nbits: int, rep: int, val: int) -> int:
    result = 0
    mask = (1 << rep) - 1
    for i in range(nbits):
        chunk = (val >> (rep * (nbits - 1 - i))) & mask
        bit = 1 if bin(chunk).count("1") * 2 > rep else 0
        result = (result << 1) | bit
    return result


ENCODED_MESSAGE = [
    815608, 2064837, 2093080, 2063879, 196608, 2067983, 10457031,
    1830912, 2067455, 2093116, 1044928, 2064407, 6262776, 2027968,
    4423680, 2068231, 2068474, 1999352, 1019903, 2093113, 2068439,
    2064455, 1831360, 1936903, 2067967, 2068456,
]


def task_5_2():
    return "".join(chr(decode_val(8, 3, v)) for v in ENCODED_MESSAGE)


@cache
def _lev(a: str, b: str, i: int, j: int) -> int:
    if i == 0 or j == 0:
        return max(i, j)
    if a[i - 1] == b[j - 1]:
        return _lev(a, b, i - 1, j - 1)
    return 1 + min(_lev(a, b, i, j - 1),
                   _lev(a, b, i - 1, j),
                   _lev(a, b, i - 1, j - 1))


def lev_dist(a: str, b: str) -> int:
    return _lev(a, b, len(a), len(b))


def _lev_dp(a, b):
    m, n = len(a), len(b)
    d = [[0] * (n + 1) for _ in range(m + 1)]
    for i in range(m + 1):
        d[i][0] = i
    for j in range(n + 1):
        d[0][j] = j
    for i in range(1, m + 1):
        for j in range(1, n + 1):
            cost = 0 if a[i - 1] == b[j - 1] else 1
            d[i][j] = min(d[i - 1][j - 1] + cost, d[i - 1][j] + 1,
                          d[i][j - 1] + 1)
    return d


def lev_dist_ops(a: str, b: str):
    d = _lev_dp(a, b)
    i, j = len(a), len(b)
    ops = []
    while i > 0 or j > 0:
        if i > 0 and j > 0 and a[i - 1] == b[j - 1] and d[i][j] == d[i - 1][j - 1]:
            i, j = i - 1, j - 1
        elif i > 0 and j > 0 and d[i][j] == d[i - 1][j - 1] + 1:
            ops.append("замена")
            i, j = i - 1, j - 1
        elif i > 0 and d[i][j] == d[i - 1][j] + 1:
            ops.append("удаление")
            i -= 1
        else:
            ops.append("вставка")
            j -= 1
    ops.reverse()
    return ops


def lev_dist_gen(a, b):
    a, b = list(a), list(b)
    d = _lev_dp(a, b)
    i, j = len(a), len(b)
    ops = []  # справа налево, чтобы индексы оставались корректными
    while i > 0 or j > 0:
        if i > 0 and j > 0 and a[i - 1] == b[j - 1] and d[i][j] == d[i - 1][j - 1]:
            i, j = i - 1, j - 1
        elif i > 0 and j > 0 and d[i][j] == d[i - 1][j - 1] + 1:
            ops.append(f"x[{i - 1}] = y[{j - 1}]")
            i, j = i - 1, j - 1
        elif i > 0 and d[i][j] == d[i - 1][j] + 1:
            ops.append(f"del x[{i - 1}]")
            i -= 1
        else:
            ops.append(f"x.insert({i}, y[{j - 1}])")
            j -= 1
    return ops


def load_dictionary(path: str):
    dictionary = {}
    with open(path, encoding="utf-8") as fh:
        for line in fh:
            parts = line.split()
            if parts:
                dictionary[parts[0]] = int(parts[1]) if len(parts) > 1 else 1
    return dictionary


def spell(text: str, dictionary) -> str:
    result = []
    for token in text.split():
        if token in dictionary:
            result.append(token)
            continue
        best = None
        for dist in (1, 2):
            candidates = [w for w in dictionary
                          if abs(len(w) - len(token)) <= dist
                          and lev_dist(w, token) == dist]
            if candidates:
                best = max(candidates, key=dictionary.get)
                break
        result.append(best if best is not None else token)
    return " ".join(result)


LOOKALIKE = {
    "a": "а", "c": "с", "e": "е", "o": "о", "p": "р",
    "x": "х", "y": "у", "k": "к", "m": "м", "t": "т",
    "h": "н", "b": "в", "n": "п", "r": "г", "u": "и",
}


def dam_lev_dist(a: str, b: str, *, transposition: bool = True,
                 lookalike: bool = True) -> int:
    m, n = len(a), len(b)
    d = [[0] * (n + 1) for _ in range(m + 1)]
    for i in range(m + 1):
        d[i][0] = i
    for j in range(n + 1):
        d[0][j] = j

    def sub_cost(x, y):
        if x == y:
            return 0
        if lookalike and (LOOKALIKE.get(x) == y or LOOKALIKE.get(y) == x):
            return 0
        return 1

    for i in range(1, m + 1):
        for j in range(1, n + 1):
            d[i][j] = min(d[i - 1][j - 1] + sub_cost(a[i - 1], b[j - 1]),
                          d[i - 1][j] + 1, d[i][j - 1] + 1)
            if (transposition and i > 1 and j > 1
                    and a[i - 1] == b[j - 2] and a[i - 2] == b[j - 1]):
                d[i][j] = min(d[i][j], d[i - 2][j - 2] + 1)
    return d[m][n]


# --- Демонстрация ---

if __name__ == "__main__":
    print("\n2:")
    print("2.1:", task_2_1())
    print("2.2:", keyword_only(a=2, b=3))
    try:
        keyword_only(2, 3)
    except TypeError as exc:
        print("2.2 позиционный:", type(exc).__name__)
    print("2.3:", task_2_3())
    print("2.4:", [task_2_4(i) for i in range(3)])
    print("2.5:", task_2_5())

    print("\n3:")
    for key, value in one_liners().items():
        print(f"  {key}: {value!r}")
    print("\n4:")
    print("\n4.1:", generate_groups()[:10], "...")
    print("4.2:", end=" ")
    my_print("свой", "print", "работает", sep="-", end="!\n")
    print("4.3:", task_4_3())

    assert ham_dist(0b10, 0b11) == 1
    assert ham_dist(0b1100, 0b0011) == 4
    assert encode_val(4, 3, 0b1011) == 0b111000111111
    assert decode_val(4, 3, 0b111_000_111_111) == 0b1011
    assert ham_dist(encode_val(4, 3, 0b1001),
                    encode_val(4, 3, 0b1000)) == 3
    print("\n5:")
    print("5.1/5.2:", task_5_2())
    assert lev_dist("столб", "слон") == 3
    print("5.3/5.4:", lev_dist_ops("столб", "слон"))
    print("5.5:")
    for line in lev_dist_gen("достаток", "остаточный"):
        print("   ", line)

    random.seed(42)
    for _ in range(200):
        a = "".join(random.choices("abc", k=random.randint(0, 8)))
        b = "".join(random.choices("abc", k=random.randint(0, 8)))
        ns = {"x": list(a), "y": list(b)}
        for line in lev_dist_gen(a, b):
            exec(line, {}, ns)
        assert ns["x"] == list(b)
    print("5.5 случайные тесты: OK")
    print("5.7:", dam_lev_dist("привет", "ghbdtn"))

