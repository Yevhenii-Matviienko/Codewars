def _all(seq, fun):
    for element in seq:
        if not fun(element):
            return False
    return True