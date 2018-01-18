LIBRARY_FILES = src/lib/OCP1.cs\
		src/lib/ProtocolDataUnits.cs\
		src/lib/Connection.cs\
		src/lib/Types.cs\
		src/lib/Controller/Base.cs\
		src/lib/Controller/Device.cs\
		src/lib/Controller/ControlClasses.cs
TEST_LIBRARY_FILES = src/lib/TestHelpers.cs

MCS = mcs -debug
MONO = mono -O=-all

AES70.dll: $(LIBRARY_FILES) Makefile
	$(MCS) -t:library $(LIBRARY_FILES) -out:$@

AES70TestHelpers.dll: AES70.dll $(TEST_LIBRARY_FILES) Makefile
	$(MCS) -r:AES70.dll -t:library $(TEST_LIBRARY_FILES) -out:$@

encoding_tests.exe: AES70.dll AES70TestHelpers.dll src/tests/SimpleEncodingTest.cs Makefile
	$(MCS) -r:AES70.dll -r:AES70TestHelpers.dll src/tests/SimpleEncodingTest.cs -out:$@

connect.exe: AES70.dll AES70TestHelpers.dll src/tests/connect.cs Makefile
	$(MCS) -r:AES70.dll -r:AES70TestHelpers.dll src/tests/connect.cs -out:$@

tests: encoding_tests.exe connect.exe

verify: tests
	mono -O=-all encoding_tests.exe
