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
using System.Collections;

namespace RecentFilesIndexer
{
	/// <summary>
	/// Summary description for NewFileList.
	/// </summary>
	public class NewFileList
	{
		private static DateTime _currentDateTime = DateTime.Now;
		private SortedList _filesCreatedLast1Day = new SortedList();
		private SortedList _filesCreatedLast7Days = new SortedList();
		private SortedList _filesCreatedLast14Days = new SortedList();
		private SortedList _filesCreatedLast30Days = new SortedList();
		private SortedList _filesCreatedLast60Days = new SortedList();
		private SortedList _filesCreatedLast90Days = new SortedList();
		private SortedList _filesCreatedLast180Days = new SortedList();

		internal void AddFile(FileInfo file){
			DateTime creationDate = file.CreationTime;
			if(creationDate >= _currentDateTime.AddDays(-1)){
				_filesCreatedLast1Day.Add(file.FullName,file);
			}else if(creationDate >= _currentDateTime.AddDays(-7)){
				_filesCreatedLast7Days.Add(file.FullName,file);
			}else if(creationDate >= _currentDateTime.AddDays(-14)){
				_filesCreatedLast14Days.Add(file.FullName,file);
			}else if(creationDate >= _currentDateTime.AddDays(-30)){
				_filesCreatedLast30Days.Add(file.FullName,file);
			}else if(creationDate >= _currentDateTime.AddDays(-60)){
				_filesCreatedLast60Days.Add(file.FullName,file);
			}else if(creationDate >= _currentDateTime.AddDays(-90)){
				_filesCreatedLast90Days.Add(file.FullName,file);
			}else if(creationDate >= _currentDateTime.AddDays(-180)){
				_filesCreatedLast180Days.Add(file.FullName,file);
			}else{
				//Do  nothing
			}			
		}

		private void AddFile1DayOld(FileInfo file){
			_filesCreatedLast1Day.Add(file.FullName,file);
		}
		private void AddFile7DaysOld(FileInfo file){
			_filesCreatedLast7Days.Add(file.FullName,file);
		}
		private void AddFile14DaysOld(FileInfo file){
			_filesCreatedLast14Days.Add(file.FullName,file);
		}
		private void AddFile30DaysOld(FileInfo file){
			_filesCreatedLast30Days.Add(file.FullName,file);
		}
		private void AddFile60DaysOld(FileInfo file){
			_filesCreatedLast60Days.Add(file.FullName,file);
		}
		private void AddFile90DaysOld(FileInfo file){
			_filesCreatedLast90Days.Add(file.FullName,file);
		}
		private void AddFile180DaysOld(FileInfo file){
			_filesCreatedLast180Days.Add(file.FullName,file);
		}

		internal SortedList FilesCreatedLast14Days {
			get {
				return _filesCreatedLast14Days;
			}
		}
		internal SortedList FilesCreatedLast180Days {
			get {
				return _filesCreatedLast180Days;
			}
		}
		internal SortedList FilesCreatedLast1Day {
			get {
				return _filesCreatedLast1Day;
			}
		}
		internal SortedList FilesCreatedLast30Days {
			get {
				return _filesCreatedLast30Days;
			}
		}
		internal SortedList FilesCreatedLast60Days {
			get {
				return _filesCreatedLast60Days;
			}
		}
		internal SortedList FilesCreatedLast7Days {
			get {
				return _filesCreatedLast7Days;
			}
		}
		internal SortedList FilesCreatedLast90Days {
			get {
				return _filesCreatedLast90Days;
			}
		}

		
	}
}
