LIBRARY_FILES = src/lib/OCP1.cs\
		src/lib/ProtocolDataUnits.cs\
		src/lib/Connection.cs\
		src/lib/Types.cs\
		src/lib/Controller/Base.cs\
		src/lib/Controller/Device.cs\
		src/lib/Controller/ControlClasses.cs\
		src/lib/Controller/ControlClassesProperties.cs
TEST_LIBRARY_FILES = src/lib/TestHelpers.cs

CONNECT_TEST_FILES = src/tests/connect.cs\
		     src/tests/microblink.cs\
		     src/tests/keepalive.cs


MCS = mcs -debug
MONO = mono -O=-all -runtime=v4.5 --debug

build/AES70.dll: $(LIBRARY_FILES) Makefile
	$(MCS) -t:library $(LIBRARY_FILES) -out:$@

build/AES70TestHelpers.dll: build/AES70.dll $(TEST_LIBRARY_FILES) Makefile
	$(MCS) -r:build/AES70.dll -t:library $(TEST_LIBRARY_FILES) -out:$@

libraries: build/AES70.dll build/AES70TestHelpers.dll

build/encoding_tests.exe: libraries src/tests/SimpleEncodingTest.cs Makefile
	$(MCS) -r:build/AES70.dll -r:build/AES70TestHelpers.dll src/tests/SimpleEncodingTest.cs -out:$@

build/connect.exe: libraries $(CONNECT_TEST_FILES) Makefile
	$(MCS) -r:build/AES70.dll -r:build/AES70TestHelpers.dll $(CONNECT_TEST_FILES) -out:$@

tests: build/encoding_tests.exe build/connect.exe

verify: tests
	mono -O=-all build/encoding_tests.exe
