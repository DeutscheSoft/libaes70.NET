LIBRARY_FILES = src/lib/OCP1.cs\
		src/lib/ProtocolDataUnits.cs\
		src/lib/Connection.cs\
		src/lib/OcaBitSet16.cs\
		src/lib/Types.cs\
		src/lib/Controller/Base.cs\
		src/lib/Controller/Device.cs\
		src/lib/Controller/ControlClasses.cs\
		src/lib/Controller/ControlClassesProperties.cs
TEST_LIBRARY_FILES = src/lib/TestHelpers.cs

TEST_FILES = src/tests/microblink.cs\
	     src/tests/keepalive.cs\
	     src/tests/run_test.cs\
	     src/tests/exists.cs\
	     src/tests/print_tree.cs\
	     src/tests/print_tree2.cs\
	     src/tests/find_object.cs\
	     src/tests/fetch_tree.cs\
	     src/tests/iterate_tree.cs\
	     src/tests/iterate_all_properties.cs\
	     src/tests/iterate_some_properties.cs

DATE=`date +%F`

MCS = mcs -debug -warnaserror
MONO = mono -O=-all -runtime=v4.5 --debug

all: tests

docs/AES70.xml:
	$(MCS) $(LIBRARY_FILES) /doc:docs/AES70.xml -t:library

doc: build/AES70.dll docs/AES70.xml build
	monodocer -assembly:build/AES70.dll -importslashdoc:docs/AES70.xml -path:docs/xml -pretty
	mdoc export-html -o docs/html docs/xml

build/AES70.dll: $(LIBRARY_FILES) Makefile build
	$(MCS) -t:library $(LIBRARY_FILES) -out:$@

build/AES70TestHelpers.dll: build/AES70.dll $(TEST_LIBRARY_FILES) Makefile build
	$(MCS) -r:build/AES70.dll -t:library $(TEST_LIBRARY_FILES) -out:$@

libraries: build/AES70.dll build/AES70TestHelpers.dll

build/encoding_tests.exe: libraries src/tests/SimpleEncodingTest.cs Makefile build
	$(MCS) -r:build/AES70.dll -r:build/AES70TestHelpers.dll src/tests/SimpleEncodingTest.cs -out:$@

build/connect.exe: libraries $(TEST_FILES) src/tests/connect.cs Makefile build
	$(MCS) -r:build/AES70.dll -r:build/AES70TestHelpers.dll $(TEST_FILES) src/tests/connect.cs -out:$@

build:
	mkdir -p $@

build/%.exe: examples/%.cs Makefile libraries build
	$(MCS) -r:build/AES70.dll $< -out:$@

tests: build/encoding_tests.exe build/connect.exe
examples: build/examples/print_changes.exe

verify: tests
	mono -O=-all build/encoding_tests.exe

release:
	rm -rf ../libaes70.NET-$(DATE) || 0
	(cd .. && git clone libaes70.NET libaes70.NET-$(DATE))
	rm -rf ../libaes70.NET-$(DATE)/.git
	(cd .. && zip -r libaes70.NET-$(DATE).zip libaes70.NET-$(DATE))
