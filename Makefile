LIBRARY_FILES = src/lib/OCP1.cs src/lib/ProtocolDataUnits.cs src/lib/Types.cs
TEST_LIBRARY_FILES = src/lib/TestHelpers.cs

AES70.dll: $(LIBRARY_FILES)
	mcs -t:library $(LIBRARY_FILES) -out:$@

AES70TestHelpers.dll: AES70.dll $(TEST_LIBRARY_FILES)
	mcs -r:AES70.dll -t:library $(TEST_LIBRARY_FILES) -out:$@

tests: AES70.dll AES70TestHelpers.dll src/tests/SimpleEncodingTest.cs
	mcs -r:AES70.dll -r:AES70TestHelpers.dll src/tests/SimpleEncodingTest.cs -out:encoding_tests.exe

verify: tests
	mono -O=-all encoding_tests.exe
