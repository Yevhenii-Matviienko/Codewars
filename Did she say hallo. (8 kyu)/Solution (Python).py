def validate_hello(greetings):
    return any(word in greetings.lower() for word in ("hello", "ciao", "salut", "hallo", "hola", "ahoj", "czesc"))