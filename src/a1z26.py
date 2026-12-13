from string import ascii_letters

while True:
	msg = input("Enter your word: ")
	for c in msg:
		if c == " ":
			print("\x1b[1D/", end="")
			continue
		idx = ascii_letters.find(c)+1
		print("_" if idx == 0 else idx, end="-")
	print("\x1b[1D ")