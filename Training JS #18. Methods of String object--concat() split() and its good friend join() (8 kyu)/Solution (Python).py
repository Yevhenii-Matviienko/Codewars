def split_and_merge(string_, separator):
    return " ".join(separator.join(word) for word in string_.split(" "))