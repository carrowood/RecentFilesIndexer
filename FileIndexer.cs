#region Header
/*****************************************************************************
RecentFilesIndexer
Copyright (C) 2005  Chris Arrowood

This program is free software; you can redistribute it and/or
modify it under the terms of the GNU General Public License
as published by the Free Software Foundation; either version 2
of the License, or (at your option) any later version.

This program is distributed in the hope that it will be useful,
but WITHOUT ANY WARRANTY; without even the implied warranty of
MERCHANTABILITY or FITNESS FOR A PARTICULAR PURPOSE.  See the
GNU General Public License for more details.

You should have received a copy of the GNU General Public License
along with this program; if not, write to the Free Software
Foundation, Inc., 51 Franklin Street, Fifth Floor, Boston, MA  02110-1301, USA

------------------------------------------------------------------------------
SVN Metadata -- Do not modify these!  SVN does it for you
	$LastChangedDate$
	$LastChangedRevision$
	$LastChangedBy$
	$HeadURL$
	$Id$ 
	
*****************************************************************************/
#endregion Header

using System;
using System.IO;

namespace RecentFilesIndexer
{
	/// <summary>
	/// Summary description for Class1.
	/// </summary>
	class FileIndexer {
		private static string dirToProcess = string.Empty;
		private static string outputDir = string.Empty;
		private NewFileList _fileList = new NewFileList();


		/// <summary>
		/// The main entry point for the application.
		/// </summary>
		[STAThread]
		static void Main(string[] args) {
			try{
				Console.WriteLine("Application Version: " + GetAssemblyVersion() + "\n\n");
				ParseApplicationArgs(args);
				FileIndexer f = new FileIndexer();
				if(dirToProcess==string.Empty) dirToProcess = Directory.GetCurrentDirectory();
				if(outputDir==string.Empty) outputDir = dirToProcess;
				f.ProcessDirectory(dirToProcess);
				f.WriteOutput();
				Console.WriteLine("\n\nDone! Completed successfully.");
			}catch(ApplicationException e){
				Console.WriteLine("\n\nError: " + e.Message);
				Console.WriteLine("\n\nPress ENTER to continue...");
				Console.ReadLine();
			}catch(Exception e){
				Console.WriteLine(e.GetType().ToString() + " encountered.  Details follow: ");
				Console.WriteLine("\nDetails: " + e.Message);
				Console.WriteLine("\nStackTrace: " + e.StackTrace);
				Console.WriteLine("\n\nPress ENTER to continue...");
				Console.ReadLine();
			}finally{
				//Console.WriteLine("\n\nPress ENTER to continue...");
				//Console.ReadLine();
			}
		}

		internal static string GetAssemblyVersion(){
			System.Version vs = new System.Version( System.Windows.Forms.Application.ProductVersion );
			return vs.ToString(4);
		}

		private void ProcessDirectory(string dir){
			DirectoryInfo dirInfo = new DirectoryInfo(dir);
			if(dirInfo.Exists){
				//Console.WriteLine("Processing directory: " + dirInfo.FullName);
				ProcessFilesInDirectory(dirInfo);
				ProcessSubDirs(dirInfo);
			}else{
				Console.WriteLine("The specified directory does not exist: " + dirInfo.FullName);
			}

		}

		private void ProcessFilesInDirectory(DirectoryInfo dirInfo){
			FileInfo[] files = dirInfo.GetFiles();
			foreach( FileInfo f in files) {
				ProcessFile(f);
			}
		}

		private void ProcessSubDirs(DirectoryInfo dirInfo){
			DirectoryInfo[] subDirs = dirInfo.GetDirectories();
			foreach( DirectoryInfo subDir in subDirs) {
				ProcessDirectory(subDir.FullName);
			}
		}

		private void ProcessFile(FileInfo file){
			_fileList.AddFile(file);
		}

		private static void  ParseApplicationArgs(string[] args) {
			if(args.Length>2){
				Console.WriteLine("Too many arguments specified.");
			}
			if(args.Length>=1){
				dirToProcess = args[0];
			}
//			if(dirToProcess.EndsWith(string.Empty + Path.DirectorySeparatorChar)){
//				dirToProcess = dirToProcess.Substring(0,dirToProcess.Length-1);
//			}
			if(args.Length>=2){
				outputDir = args[1];
//				if(outputDir.EndsWith(string.Empty + Path.DirectorySeparatorChar)){
//					outputDir = outputDir.Substring(0,outputDir.Length-1);
//				}
			}
		}

		private void WriteOutput(){
			HTMLWriter writer = new HTMLWriter(_fileList);
			string outFile = writer.Generate(dirToProcess, outputDir);
			System.Diagnostics.Process.Start(outFile);
		}
	}
}
