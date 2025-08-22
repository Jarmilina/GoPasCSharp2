using AC = _02._04_AbstractClass;

//Stream stream = new Stream();

AC.FileStream fs = new AC.FileStream();
fs.Open();
fs.Close();

AC.Stream[] streams = new AC.Stream[2];
streams[0] = new AC.FileStream();
streams[1] = new AC.MemoryStream();

OpenStreams(streams);
CloseStreams(streams);

static void OpenStreams(AC.Stream[] streams)
{
	foreach (AC.Stream item in streams)
	{
		item.Open();
	}
}

static void CloseStreams(AC.Stream[] streams)
{
	foreach (AC.Stream item in streams)
	{
		item.Close();
	}
}