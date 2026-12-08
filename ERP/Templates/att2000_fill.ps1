# Fills a copy of att2000_template.mdb (ZKTeco Attendance Management database) with punches,
# so HR can open the logs in the old software. Uses the Jet 4.0 engine that ships with every
# Windows — nothing to install — but Jet is 32-bit only, so the API runs this script through
# the 32-bit PowerShell (SysWOW64).
#
# Input: UTF-8 text, one record per line, tab separated:
#   M <number> <alias> <serial>                               a machine   (Machines)
#   U <userid> <badge> <name>                                 an employee (USERINFO)
#   P <userid> <yyyy-MM-dd HH:mm:ss> <I|O> <verify> <sensor> <serial>   a punch (CHECKINOUT)
# Output (stdout): "OK machines=<n> users=<n> punches=<n> skipped=<n>"
param(
    [Parameter(Mandatory = $true)][string]$Mdb,
    [Parameter(Mandatory = $true)][string]$InputFile
)
$ErrorActionPreference = 'Stop'
if ([Environment]::Is64BitProcess) { throw 'Run this in the 32-bit PowerShell: the Jet 4.0 engine is 32-bit only.' }

$cn = New-Object System.Data.OleDb.OleDbConnection("Provider=Microsoft.Jet.OLEDB.4.0;Data Source=$Mdb;Mode=Share Exclusive")
$cn.Open()
$tx = $cn.BeginTransaction()

function New-Insert([string]$sql, $types) {
    $c = $cn.CreateCommand()
    $c.Transaction = $tx
    $c.CommandText = $sql
    $i = 0
    foreach ($t in $types) { [void]$c.Parameters.Add("p$i", $t); $i++ }
    return $c
}
$int  = [System.Data.OleDb.OleDbType]::Integer
$text = [System.Data.OleDb.OleDbType]::VarWChar
$date = [System.Data.OleDb.OleDbType]::Date

$machineCmd = New-Insert "INSERT INTO Machines (MachineAlias, ConnectType, IP, Port, MachineNumber, IsHost, Enabled, sn) VALUES (?, 1, '', 4370, ?, 0, 1, ?)" @($text, $int, $text)
$userCmd    = New-Insert "INSERT INTO USERINFO (USERID, Badgenumber, Name, DEFAULTDEPTID, ATT, INLATE, OUTEARLY, OVERTIME, SEP, HOLIDAY) VALUES (?, ?, ?, 1, 1, 1, 1, 1, 1, 1)" @($int, $text, $text)
$punchCmd   = New-Insert "INSERT INTO CHECKINOUT (USERID, CHECKTIME, CHECKTYPE, VERIFYCODE, SENSORID, WorkCode, sn, UserExtFmt) VALUES (?, ?, ?, ?, ?, '0', ?, 0)" @($int, $date, $text, $int, $text, $text)

$culture = [System.Globalization.CultureInfo]::InvariantCulture
$machines = 0; $users = 0; $punches = 0; $skipped = 0; $sinceCommit = 0

foreach ($line in [System.IO.File]::ReadLines($InputFile, [System.Text.Encoding]::UTF8)) {
    if ($line.Length -eq 0) { continue }
    $f = $line.Split("`t")
    try {
        switch ($f[0]) {
            'M' {
                $machineCmd.Parameters[0].Value = $f[2]
                $machineCmd.Parameters[1].Value = [int]$f[1]
                $machineCmd.Parameters[2].Value = $f[3]
                [void]$machineCmd.ExecuteNonQuery(); $machines++
            }
            'U' {
                $userCmd.Parameters[0].Value = [int]$f[1]
                $userCmd.Parameters[1].Value = $f[2]
                $userCmd.Parameters[2].Value = $f[3]
                [void]$userCmd.ExecuteNonQuery(); $users++
            }
            'P' {
                $punchCmd.Parameters[0].Value = [int]$f[1]
                $punchCmd.Parameters[1].Value = [datetime]::ParseExact($f[2], 'yyyy-MM-dd HH:mm:ss', $culture)
                $punchCmd.Parameters[2].Value = $f[3]
                $punchCmd.Parameters[3].Value = [int]$f[4]
                $punchCmd.Parameters[4].Value = $f[5]
                $punchCmd.Parameters[5].Value = $f[6]
                [void]$punchCmd.ExecuteNonQuery(); $punches++
            }
        }
    }
    catch [System.Data.OleDb.OleDbException] {
        # The same employee punching twice in the same second (e.g. on two machines): the
        # CHECKINOUT index (USERID + CHECKTIME) allows one, exactly as the old software does.
        $skipped++
    }

    # Commit in batches so one huge transaction never runs Jet out of memory.
    $sinceCommit++
    if ($sinceCommit -ge 20000) {
        $tx.Commit()
        $tx = $cn.BeginTransaction()
        $machineCmd.Transaction = $tx; $userCmd.Transaction = $tx; $punchCmd.Transaction = $tx
        $sinceCommit = 0
    }
}

$tx.Commit()
$cn.Close()
"OK machines=$machines users=$users punches=$punches skipped=$skipped"
