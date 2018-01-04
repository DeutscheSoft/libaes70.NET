LIBRARY_FILES = src/lib/OCP1.cs src/lib/ProtocolDataUnits.cs src/lib/Types.cs

AES70.dll: $(LIBRARY_FILES)
	mcs -t:library $(LIBRARY_FILES) -out:$@

AES70TestHelpers.dll: AES70.dll
	mcs -r:AES70.dll -t:library src/lib/TestHelpers.cs -out:$@

tests: AES70.dll AES70TestHelpers.dll src/tests/SimpleEncodingTest.cs
	mcs -r:AES70.dll -r:AES70TestHelpers.dll src/tests/SimpleEncodingTest.cs -out:encoding_tests.exe
